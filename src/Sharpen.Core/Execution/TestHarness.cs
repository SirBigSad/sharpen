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
/// Runs a program's tests instead of the program, one after another, as xUnit does: a new instance of the class for
/// each test, [InlineData] values converted to the parameters' types, and async tests awaited. A failed assertion
/// or an exception fails only its own test; Stop ends the whole run.
/// </summary>
internal static class TestHarness
{
    private const BindingFlags AnyMethod = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

    public static void Run(Assembly program, IReadOnlyList<TestCase> tests, RunSession session)
    {
        foreach (var test in tests)
        {
            session.StopToken.ThrowIfCancellationRequested();
            session.AddTestResult(RunOne(program, test, session));
        }
    }

    private static TestResult RunOne(Assembly program, TestCase test, RunSession session)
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
                ?? throw new InvalidOperationException($"{test.MethodName} needs {arguments.Count} parameters to match its [InlineData].");
            var instance = method.IsStatic ? null : Activator.CreateInstance(type, nonPublic: true);
            var values = method.GetParameters().Select((parameter, i) => Coerce(arguments[i], parameter.ParameterType)).ToArray();

            if (method.Invoke(instance, values) is Task task)
            {
                task.GetAwaiter().GetResult();
            }

            (instance as IDisposable)?.Dispose();
            return new TestResult(test, TestOutcome.Passed, stopwatch.Elapsed, null);
        }
        catch (Exception exception)
        {
            var cause = exception is TargetInvocationException { InnerException: { } inner } ? inner : exception;
            if (cause is OperationCanceledException && session.StopToken.IsCancellationRequested)
            {
                ExceptionDispatchInfo.Throw(cause);
            }

            return new TestResult(test, TestOutcome.Failed, stopwatch.Elapsed, Describe(cause));
        }
    }

    /// <summary>An assertion's own message, or the exception's type and message for anything else.</summary>
    private static string Describe(Exception exception) =>
        exception.GetType().FullName == TestingSource.FailureTypeName
            ? exception.Message
            : $"{exception.GetType().Name}: {exception.Message}";

    /// <summary>[InlineData] values as the parameter wants them: 3 for a long, an enum from its number, an array of a type.</summary>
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
}
