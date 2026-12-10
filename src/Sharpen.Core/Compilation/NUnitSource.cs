namespace Sharpen.Core.Compilation;

/// <summary>
/// The part of NUnit that Unity's tests are written with, compiled into every program next to Sharpen's xUnit: [Test],
/// [TestCase], [SetUp], [TearDown], [OneTimeSetUp], [OneTimeTearDown] and [Ignore], the classic asserts and Assert.That
/// with Is, Does and Has, with NUnit's names and signatures, so tests written here run unchanged in Unity's Test Runner.
/// Sharpen finds and runs the tests itself (see TestDiscovery and TestHarness): as NUnit does, one object of a test
/// class serves all its tests.
/// </summary>
internal static class NUnitSource
{
    public const string FileName = "Sharpen.NUnit.g.cs";

    /// <summary>The exception a failed assertion throws. Its message is the plain description of what went wrong.</summary>
    public const string FailureTypeName = "NUnit.Framework.AssertionException";

    public const string TestTypeName = "NUnit.Framework.TestAttribute";

    public const string TestCaseTypeName = "NUnit.Framework.TestCaseAttribute";

    public const string IgnoreTypeName = "NUnit.Framework.IgnoreAttribute";

    public const string SetUpTypeName = "NUnit.Framework.SetUpAttribute";

    public const string TearDownTypeName = "NUnit.Framework.TearDownAttribute";

    public const string OneTimeSetUpTypeName = "NUnit.Framework.OneTimeSetUpAttribute";

    public const string OneTimeTearDownTypeName = "NUnit.Framework.OneTimeTearDownAttribute";

    public const string Text = """
        namespace NUnit.Framework
        {
            // Inside the namespace, so a learner's own class called Exception or List can't get in the way.
            using System;
            using System.Collections;
            using System.Globalization;
            using System.Linq;

            /// <summary>Code that an assertion runs, such as the code that should throw.</summary>
            public delegate void TestDelegate();

            /// <summary>Marks a method as a test.</summary>
            [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
            public sealed class TestAttribute : Attribute
            {
                public string? Description { get; set; }
            }

            /// <summary>One set of arguments for a test method: the method runs once for each [TestCase].</summary>
            [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
            public sealed class TestCaseAttribute : Attribute
            {
                public TestCaseAttribute(params object?[]? arguments) => Arguments = arguments ?? new object?[] { null };

                public object?[] Arguments { get; }
            }

            /// <summary>Marks a class as holding tests. NUnit finds the tests without it; it's there to say so.</summary>
            [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
            public sealed class TestFixtureAttribute : Attribute
            {
            }

            /// <summary>Runs before each test in the class.</summary>
            [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
            public sealed class SetUpAttribute : Attribute
            {
            }

            /// <summary>Runs after each test in the class, even one that failed.</summary>
            [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
            public sealed class TearDownAttribute : Attribute
            {
            }

            /// <summary>Runs once, before the class's first test.</summary>
            [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
            public sealed class OneTimeSetUpAttribute : Attribute
            {
            }

            /// <summary>Runs once, after the class's last test.</summary>
            [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
            public sealed class OneTimeTearDownAttribute : Attribute
            {
            }

            /// <summary>Skips a test, or every test in a class, giving the reason.</summary>
            [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
            public sealed class IgnoreAttribute : Attribute
            {
                public IgnoreAttribute(string reason) => Reason = reason;

                public string Reason { get; }
            }

            /// <summary>Thrown when an assertion fails.</summary>
            public class AssertionException : Exception
            {
                public AssertionException(string message)
                    : base(message)
                {
                }
            }

            public static class Assert
            {
                public static void That(bool condition) => That(condition, Is.True, null);

                public static void That(bool condition, string? message) => That(condition, Is.True, message);

                public static void That<TActual>(TActual actual, IResolveConstraint expression) => That(actual, expression, null);

                public static void That<TActual>(TActual actual, IResolveConstraint expression, string? message)
                {
                    var constraint = expression.Resolve();
                    if (!constraint.Matches(actual))
                    {
                        Fail((message is null ? string.Empty : message + "\n")
                            + $"Expected: {constraint.Description}\nBut was:  {constraint.Shown(actual)}");
                    }
                }

                public static void AreEqual(object? expected, object? actual) => That(actual, Is.EqualTo(expected));

                public static void AreEqual(object? expected, object? actual, string? message) => That(actual, Is.EqualTo(expected), message);

                public static void AreEqual(double expected, double actual, double delta) => That(actual, Is.EqualTo(expected).Within(delta));

                public static void AreNotEqual(object? expected, object? actual) => That(actual, Is.Not.EqualTo(expected));

                public static void AreSame(object? expected, object? actual) => That(actual, Is.SameAs(expected));

                public static void AreNotSame(object? expected, object? actual) => That(actual, Is.Not.SameAs(expected));

                public static void IsTrue(bool condition) => That(condition, Is.True);

                public static void IsTrue(bool condition, string? message) => That(condition, Is.True, message);

                public static void IsFalse(bool condition) => That(condition, Is.False);

                public static void IsFalse(bool condition, string? message) => That(condition, Is.False, message);

                public static void IsNull(object? anObject) => That(anObject, Is.Null);

                public static void IsNotNull(object? anObject) => That(anObject, Is.Not.Null);

                public static void IsEmpty(IEnumerable collection) => That(collection, Is.Empty);

                public static void IsNotEmpty(IEnumerable collection) => That(collection, Is.Not.Empty);

                public static void Greater(IComparable arg1, IComparable arg2) => That(arg1, Is.GreaterThan(arg2));

                public static void Less(IComparable arg1, IComparable arg2) => That(arg1, Is.LessThan(arg2));

                /// <summary>Runs the code and checks it throws exactly a TActual, which it gives back.</summary>
                public static TActual Throws<TActual>(TestDelegate code)
                    where TActual : Exception
                {
                    try
                    {
                        code();
                    }
                    catch (Exception exception) when (exception.GetType() == typeof(TActual))
                    {
                        return (TActual)exception;
                    }
                    catch (Exception exception)
                    {
                        Fail($"Expected: {typeof(TActual).Name}\nBut was:  {exception.GetType().Name}: {exception.Message}");
                    }

                    Fail($"Expected: {typeof(TActual).Name}\nBut was:  nothing was thrown");
                    return null!;
                }

                public static void DoesNotThrow(TestDelegate code)
                {
                    try
                    {
                        code();
                    }
                    catch (Exception exception)
                    {
                        Fail($"Expected: no exception\nBut was:  {exception.GetType().Name}: {exception.Message}");
                    }
                }

                public static void Fail(string message) => throw new AssertionException(message);
            }

            /// <summary>Something Assert.That checks against, such as Is.EqualTo(10).</summary>
            public interface IResolveConstraint
            {
                Constraint Resolve();
            }

            /// <summary>A check on a value: whether it passes, and how to describe what was expected.</summary>
            public abstract class Constraint : IResolveConstraint
            {
                private const int ShownItems = 10;

                public abstract string Description { get; }

                public abstract bool Matches(object? actual);

                public Constraint Resolve() => this;

                /// <summary>The value that failed, as NUnit shows it: text in quotes, lists by their first few items.</summary>
                public virtual string Shown(object? actual) => Show(actual);

                internal static string Show(object? value) => value switch
                {
                    null => "null",
                    string text => $"\"{text}\"",
                    char character => $"'{character}'",
                    bool flag => flag ? "True" : "False",
                    IEnumerable items => "< " + string.Join(", ", items.Cast<object?>().Take(ShownItems).Select(Show))
                        + (items.Cast<object?>().Skip(ShownItems).Any() ? ", ..." : string.Empty) + " >",
                    IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
                    _ => value.ToString() ?? string.Empty,
                };

                /// <summary>Equal as NUnit means it: numbers by value whatever their types, collections item by item.</summary>
                internal static bool AreEqual(object? expected, object? actual, double tolerance)
                {
                    if (IsNumber(expected) && IsNumber(actual))
                    {
                        return Math.Abs(Convert.ToDouble(expected, CultureInfo.InvariantCulture) - Convert.ToDouble(actual, CultureInfo.InvariantCulture)) <= tolerance;
                    }

                    if (expected is IEnumerable expectedItems and not string && actual is IEnumerable actualItems and not string)
                    {
                        var left = expectedItems.Cast<object?>().ToList();
                        var right = actualItems.Cast<object?>().ToList();
                        return left.Count == right.Count && left.Zip(right).All(pair => AreEqual(pair.First, pair.Second, tolerance));
                    }

                    return Equals(expected, actual);
                }

                internal static int Compare(object? actual, object expected)
                {
                    if (IsNumber(actual) && IsNumber(expected))
                    {
                        return Convert.ToDouble(actual, CultureInfo.InvariantCulture).CompareTo(Convert.ToDouble(expected, CultureInfo.InvariantCulture));
                    }

                    return actual is IComparable comparable
                        ? comparable.CompareTo(expected)
                        : throw new ArgumentException($"{Show(actual)} can't be compared.");
                }

                private static bool IsNumber(object? value) =>
                    value is sbyte or byte or short or ushort or int or uint or long or ulong or float or double or decimal;
            }

            public sealed class EqualConstraint : Constraint
            {
                private readonly object? _expected;
                private double _tolerance;

                public EqualConstraint(object? expected) => _expected = expected;

                public override string Description => _tolerance == 0 ? Show(_expected) : $"{Show(_expected)} +/- {Show(_tolerance)}";

                /// <summary>Lets a number be this far from the expected one, for amounts that don't come out exact.</summary>
                public EqualConstraint Within(double amount)
                {
                    _tolerance = amount;
                    return this;
                }

                public override bool Matches(object? actual) => AreEqual(_expected, actual, _tolerance);
            }

            /// <summary>A check written as a description and a test of the value.</summary>
            public sealed class PredicateConstraint : Constraint
            {
                private readonly Func<object?, bool> _test;

                public PredicateConstraint(string description, Func<object?, bool> test)
                {
                    Description = description;
                    _test = test;
                }

                public override string Description { get; }

                public override bool Matches(object? actual) => _test(actual);
            }

            public sealed class NotConstraint : Constraint
            {
                private readonly Constraint _inner;

                public NotConstraint(Constraint inner) => _inner = inner;

                public override string Description => $"not {_inner.Description}";

                public override bool Matches(object? actual) => !_inner.Matches(actual);
            }

            /// <summary>The checks Is and Is.Not both offer; Is.Not turns each one round.</summary>
            public sealed class ConstraintExpression
            {
                private readonly bool _negated;

                internal ConstraintExpression(bool negated) => _negated = negated;

                public Constraint True => Make(new PredicateConstraint("True", actual => actual is true));

                public Constraint False => Make(new PredicateConstraint("False", actual => actual is false));

                public Constraint Null => Make(new PredicateConstraint("null", actual => actual is null));

                public Constraint Empty => Make(new PredicateConstraint("<empty>", actual => actual switch
                {
                    string text => text.Length == 0,
                    IEnumerable items => !items.Cast<object?>().Any(),
                    _ => false,
                }));

                public Constraint EqualTo(object? expected) => Make(new EqualConstraint(expected));

                public Constraint SameAs(object? expected) => Make(new PredicateConstraint($"same as {Constraint.Show(expected)}", actual => ReferenceEquals(actual, expected)));

                public Constraint GreaterThan(object expected) => Ordered("greater than", expected, order => order > 0);

                public Constraint GreaterThanOrEqualTo(object expected) => Ordered("greater than or equal to", expected, order => order >= 0);

                public Constraint LessThan(object expected) => Ordered("less than", expected, order => order < 0);

                public Constraint LessThanOrEqualTo(object expected) => Ordered("less than or equal to", expected, order => order <= 0);

                public Constraint InRange(object from, object to) => Make(new PredicateConstraint(
                    $"in range ({Constraint.Show(from)},{Constraint.Show(to)})",
                    actual => actual is not null && Constraint.Compare(actual, from) >= 0 && Constraint.Compare(actual, to) <= 0));

                private Constraint Ordered(string words, object expected, Func<int, bool> passes) =>
                    Make(new PredicateConstraint($"{words} {Constraint.Show(expected)}", actual => actual is not null && passes(Constraint.Compare(actual, expected))));

                private Constraint Make(Constraint constraint) => _negated ? new NotConstraint(constraint) : constraint;
            }

            /// <summary>Checks on a value, for Assert.That: Is.EqualTo(10), Is.True, Is.Not.Null and the rest.</summary>
            public static class Is
            {
                private static readonly ConstraintExpression Plain = new(negated: false);

                public static ConstraintExpression Not { get; } = new(negated: true);

                public static Constraint True => Plain.True;

                public static Constraint False => Plain.False;

                public static Constraint Null => Plain.Null;

                public static Constraint Empty => Plain.Empty;

                public static EqualConstraint EqualTo(object? expected) => new(expected);

                public static Constraint SameAs(object? expected) => Plain.SameAs(expected);

                public static Constraint GreaterThan(object expected) => Plain.GreaterThan(expected);

                public static Constraint GreaterThanOrEqualTo(object expected) => Plain.GreaterThanOrEqualTo(expected);

                public static Constraint LessThan(object expected) => Plain.LessThan(expected);

                public static Constraint LessThanOrEqualTo(object expected) => Plain.LessThanOrEqualTo(expected);

                public static Constraint InRange(object from, object to) => Plain.InRange(from, to);
            }

            /// <summary>Checks on text and collections: Does.Contain, Does.StartWith and Does.EndWith.</summary>
            public static class Does
            {
                /// <summary>Text that contains a piece of text, or a collection that holds an item.</summary>
                public static Constraint Contain(object? expected) => new PredicateConstraint($"containing {Constraint.Show(expected)}", actual => actual switch
                {
                    string text => expected is string piece && text.Contains(piece, StringComparison.Ordinal),
                    IEnumerable items => items.Cast<object?>().Any(item => Constraint.AreEqual(expected, item, 0)),
                    _ => false,
                });

                public static Constraint StartWith(string expected) =>
                    new PredicateConstraint($"String starting with {Constraint.Show(expected)}", actual => actual is string text && text.StartsWith(expected, StringComparison.Ordinal));

                public static Constraint EndWith(string expected) =>
                    new PredicateConstraint($"String ending with {Constraint.Show(expected)}", actual => actual is string text && text.EndsWith(expected, StringComparison.Ordinal));
            }

            /// <summary>Checks on what a value has: Has.Count.EqualTo(3).</summary>
            public static class Has
            {
                public static CountExpression Count { get; } = new();
            }

            public sealed class CountExpression
            {
                internal CountExpression()
                {
                }

                public Constraint EqualTo(int expected) => new CountConstraint(expected);
            }

            public sealed class CountConstraint : Constraint
            {
                private readonly int _expected;

                public CountConstraint(int expected) => _expected = expected;

                public override string Description => $"property Count equal to {_expected}";

                public override bool Matches(object? actual) => actual is IEnumerable items and not string && items.Cast<object?>().Count() == _expected;

                public override string Shown(object? actual) =>
                    actual is IEnumerable items and not string ? items.Cast<object?>().Count().ToString(CultureInfo.InvariantCulture) : Show(actual);
            }
        }
        """;
}
