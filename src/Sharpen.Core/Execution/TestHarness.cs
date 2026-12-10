using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.ExceptionServices;
using Sharpen.Core.Compilation;

namespace Sharpen.Core.Execution;

public enum TestOutcome
{
    Passed,
    Failed,
    Skipped,
}

/// <summary>How one test went. <see cref="Message"/> says why it failed, or why it was skipped.</summary>
public sealed record TestResult(TestCase Test, TestOutcome Outcome, TimeSpan Duration, string? Message);

/// <summary>
/// Runs a program's tests instead of the program, one after another. An xUnit test gets a new object of its class,
/// disposed of afterwards; NUnit's tests, as Unity's are, share one object per class, with [OneTimeSetUp] before the
/// class's first test, [SetUp] and [TearDown] around each, and [OneTimeTearDown] once they've all run. Test data is
/// converted to the parameters' types, async tests are awaited, and a [UnityTest] is played over frames by Sharpen Engine.
/// A failed assertion or an exception fails only its own test; Stop ends the whole run.
/// </summary>
internal static class TestHarness
{
    private const BindingFlags AnyMethod = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

    public static void Run(Assembly program, IReadOnlyList<TestCase> tests, RunSession session)
    {
        var fixtures = new NUnitFixtures();
        foreach (var test in tests)
        {
            session.StopToken.ThrowIfCancellationRequested();
            session.AddTestResult(RunOne(program, test, fixtures, session));
        }

        foreach (var result in fixtures.FinishAll(session))
        {
            session.AddTestResult(result);
        }
    }

    private static TestResult RunOne(Assembly program, TestCase test, NUnitFixtures fixtures, RunSession session)
    {
        if (test.SkipReason is { } reason)
        {
            return new TestResult(test, TestOutcome.Skipped, TimeSpan.Zero, reason);
        }

        var stopwatch = Stopwatch.StartNew();
        try
        {
            var arguments = test.Arguments ?? [];
            var type = program.GetType(test.TypeName)
                ?? throw new InvalidOperationException($"The class {test.TypeName} wasn't found.");
            var method = type.GetMethods(AnyMethod).FirstOrDefault(m => m.Name == test.MethodName && m.GetParameters().Length == arguments.Count)
                ?? throw new InvalidOperationException($"{test.MethodName} needs {arguments.Count} parameters to match its test data.");
            var values = method.GetParameters().Select((parameter, i) => Coerce(arguments[i], parameter.ParameterType)).ToArray();
            if (test.Library == TestLibrary.NUnit)
            {
                fixtures.Run(program, type, method, values, test);
            }
            else
            {
                RunXUnit(type, method, values);
            }

            return new TestResult(test, TestOutcome.Passed, stopwatch.Elapsed, null);
        }
        catch (Exception exception)
        {
            return Failed(test, exception, stopwatch.Elapsed, session);
        }
    }

    /// <summary>xUnit's way: a new object for the test, disposed of afterwards, whether the test passed or not.</summary>
    private static void RunXUnit(Type type, MethodInfo method, object?[] values)
    {
        var instance = method.IsStatic ? null : Activator.CreateInstance(type, nonPublic: true);
        try
        {
            Finish(Call(method, instance, values));
        }
        finally
        {
            (instance as IDisposable)?.Dispose();
        }
    }

    private static object? Call(MethodInfo method, object? instance, object?[] values) =>
        method.Invoke(instance, BindingFlags.DoNotWrapExceptions, binder: null, values, culture: null);

    /// <summary>Waits for an async test to finish, so what it throws fails it.</summary>
    private static void Finish(object? returned)
    {
        if (returned is Task task)
        {
            task.GetAwaiter().GetResult();
        }
    }

    private static TestResult Failed(TestCase test, Exception exception, TimeSpan duration, RunSession session)
    {
        var cause = exception is TargetInvocationException { InnerException: { } inner } ? inner : exception;
        if (cause is OperationCanceledException && session.StopToken.IsCancellationRequested)
        {
            ExceptionDispatchInfo.Throw(cause);
        }

        return new TestResult(test, TestOutcome.Failed, duration, Describe(cause));
    }

    /// <summary>An assertion's own message, or the exception's type and message for anything else.</summary>
    private static string Describe(Exception exception) =>
        exception.GetType().FullName is TestingSource.FailureTypeName or NUnitSource.FailureTypeName
            ? exception.Message
            : $"{exception.GetType().Name}: {exception.Message}";

    /// <summary>Test data as the parameter wants it: 3 for a long, an enum from its number, an array of a type.</summary>
    private static object? Coerce(object? value, Type type)
    {
        var target = Nullable.GetUnderlyingType(type) ?? type;
        if (value is null || target.IsInstanceOfType(value))
        {
            return value;
        }

        if (target.IsEnum)
        {
            return Enum.ToObject(target, value);
        }

        if (value is object?[] items && target.GetElementType() is { } elementType)
        {
            var array = Array.CreateInstance(elementType, items.Length);
            for (var i = 0; i < items.Length; i++)
            {
                array.SetValue(Coerce(items[i], elementType), i);
            }

            return array;
        }

        return Convert.ChangeType(value, target, CultureInfo.InvariantCulture);
    }

    /// <summary>NUnit's way: one object per test class, made and set up before its first test and shared by them all.</summary>
    private sealed class NUnitFixtures
    {
        private readonly Dictionary<Type, Fixture> _fixtures = new();
        private readonly List<Type> _order = [];

        public void Run(Assembly program, Type type, MethodInfo method, object?[] values, TestCase test)
        {
            if (!_fixtures.TryGetValue(type, out var fixture))
            {
                fixture = Fixture.Make(type, test);
                _fixtures[type] = fixture;
                _order.Add(type);
            }

            fixture.SetUpFailure?.Throw();
            foreach (var setUp in Marked(type, NUnitSource.SetUpTypeName))
            {
                Call(setUp, fixture.Instance, []);
            }

            try
            {
                var returned = Call(method, fixture.Instance, values);
                if (returned is IEnumerator routine && method.GetCustomAttributes().Any(a => a.GetType().FullName == EngineSource.UnityTestTypeName))
                {
                    Play(program, routine);
                }
                else
                {
                    Finish(returned);
                }
            }
            catch
            {
                // The test's own failure is the one to report, so a teardown that also fails is left unreported.
                TearDown(type, fixture.Instance, quietly: true);
                throw;
            }

            TearDown(type, fixture.Instance, quietly: false);
        }

        /// <summary>
        /// Runs each class's [OneTimeTearDown] and disposes of its object, after all the tests. One that fails is reported as
        /// a failed result of its own, under its class.
        /// </summary>
        public IEnumerable<TestResult> FinishAll(RunSession session)
        {
            foreach (var type in _order)
            {
                var fixture = _fixtures[type];
                if (fixture.SetUpFailure is not null)
                {
                    continue;
                }

                foreach (var oneTimeTearDown in Marked(type, NUnitSource.OneTimeTearDownTypeName).Reverse())
                {
                    var stopwatch = Stopwatch.StartNew();
                    var name = fixture.FirstTest with { MethodName = oneTimeTearDown.Name, DisplayName = $"{type.Name}.{oneTimeTearDown.Name}", Arguments = null };
                    TestResult? failure = null;
                    try
                    {
                        Call(oneTimeTearDown, fixture.Instance, []);
                    }
                    catch (Exception exception)
                    {
                        failure = Failed(name, exception, stopwatch.Elapsed, session);
                    }

                    if (failure is not null)
                    {
                        yield return failure;
                    }
                }

                (fixture.Instance as IDisposable)?.Dispose();
            }
        }

        /// <summary>A [UnityTest]: Sharpen Engine plays its coroutine over frames and throws what it threw.</summary>
        private static void Play(Assembly program, IEnumerator routine)
        {
            var runner = program.GetType(EngineSource.UnityTestRunnerTypeName)?.GetMethod("Run", BindingFlags.Public | BindingFlags.Static)
                ?? throw new InvalidOperationException("A [UnityTest] runs in Sharpen Engine, so the program needs using Sharpen.Engine;.");
            Call(runner, null, [routine]);
        }

        private static void TearDown(Type type, object? instance, bool quietly)
        {
            foreach (var tearDown in Marked(type, NUnitSource.TearDownTypeName).Reverse())
            {
                try
                {
                    Call(tearDown, instance, []);
                }
                catch (Exception) when (quietly)
                {
                    // Left unreported: the test's own failure says more.
                }
            }
        }

        /// <summary>The class's methods with an attribute, a base class's before its derived class's, as NUnit runs set-ups.</summary>
        private static IEnumerable<MethodInfo> Marked(Type type, string attributeTypeName)
        {
            const BindingFlags Declared = AnyMethod | BindingFlags.DeclaredOnly;
            var classes = new Stack<Type>();
            for (var current = type; current is not null && current != typeof(object); current = current.BaseType)
            {
                classes.Push(current);
            }

            return classes.SelectMany(c => c.GetMethods(Declared))
                .Where(m => m.GetParameters().Length == 0 && m.GetCustomAttributes(inherit: false).Any(a => a.GetType().FullName == attributeTypeName))
                .ToList();
        }

        /// <summary>A test class's one object, made with its [OneTimeSetUp] run, or what that set-up threw.</summary>
        private sealed record Fixture(object? Instance, TestCase FirstTest, ExceptionDispatchInfo? SetUpFailure)
        {
            public static Fixture Make(Type type, TestCase firstTest)
            {
                var instance = type is { IsAbstract: true, IsSealed: true } ? null : Activator.CreateInstance(type, nonPublic: true);
                try
                {
                    foreach (var oneTimeSetUp in Marked(type, NUnitSource.OneTimeSetUpTypeName))
                    {
                        Call(oneTimeSetUp, instance, []);
                    }

                    return new Fixture(instance, firstTest, null);
                }
                catch (Exception exception) when (exception is not OperationCanceledException)
                {
                    return new Fixture(instance, firstTest, ExceptionDispatchInfo.Capture(exception));
                }
            }
        }
    }
}
