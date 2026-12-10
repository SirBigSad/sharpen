using Sharpen.Core.Execution;

namespace Sharpen.Core.Tests;

/// <summary>The NUnit that's built into every program, as Unity's tests use it, and [UnityTest] in Sharpen Engine.</summary>
public class NUnitTests
{
    private const string BagTests = """
        using NUnit.Framework;

        [TestFixture]
        public class BagTests
        {
            private static int s_objects;
            private List<string> _bag = new();
            private int _setUps;

            public BagTests() => s_objects++;

            [OneTimeSetUp]
            public void Once() => _setUps = 0;

            [SetUp]
            public void Fresh()
            {
                _bag = new List<string>();
                _setUps++;
            }

            [Test]
            public void Starts_empty() => Assert.That(_bag, Is.Empty);

            [Test]
            public void Holds_what_goes_in()
            {
                _bag.Add("rope");
                Assert.That(_bag, Has.Count.EqualTo(1));
                Assert.That(_bag, Does.Contain("rope"));
            }

            [Test]
            public void Shares_one_object_with_a_set_up_before_each_test()
            {
                Assert.AreEqual(1, s_objects);
                Assert.That(_setUps, Is.EqualTo(3));
            }

            [TestCase(10, 3, 7)]
            [TestCase(2, 5, 0)]
            public void Hits(int attack, int armour, int expected) => Assert.That(Math.Max(0, attack - armour), Is.EqualTo(expected));

            [Test]
            public void Compares_numbers_and_text()
            {
                Assert.That(12, Is.GreaterThan(10));
                Assert.That(0.1 + 0.2, Is.EqualTo(0.3).Within(0.0001));
                Assert.That("Iron Sword", Does.StartWith("Iron"));
                Assert.That("rope", Is.Not.Null);
                Assert.IsNull(null);
                Assert.Throws<ArgumentException>(() => throw new ArgumentException("No."));
            }

            [Test, Ignore("Not written yet")]
            public void Later() => throw new NotImplementedException();

            [Test]
            public void Wrong_on_purpose() => Assert.That(7, Is.EqualTo(8));
        }
        """;

    [Fact]
    public void Finds_tests_and_test_case_rows()
    {
        var result = TestSupport.Compile(BagTests);

        Assert.True(result.Succeeded, string.Join("\n", result.Diagnostics.Select(d => d.Message)));
        Assert.Equal(
            new[]
            {
                "BagTests.Starts_empty", "BagTests.Holds_what_goes_in", "BagTests.Shares_one_object_with_a_set_up_before_each_test",
                "BagTests.Hits(10, 3, 7)", "BagTests.Hits(2, 5, 0)", "BagTests.Compares_numbers_and_text", "BagTests.Later",
                "BagTests.Wrong_on_purpose",
            },
            result.Tests.Select(t => t.DisplayName));
        Assert.Equal("Not written yet", result.Tests.Single(t => t.MethodName == "Later").SkipReason);
    }

    [Fact]
    public async Task One_object_serves_every_test_with_set_up_before_each()
    {
        var compiled = TestSupport.Compile(BagTests);
        var session = new ProgramRunner().Start(compiled.Image!, new RunOptions { Tests = compiled.Tests, Interactive = false });

        Assert.Equal(RunState.Completed, await TestSupport.WaitAsync(session));
        var results = session.TestResults.ToDictionary(r => r.Test.DisplayName);
        Assert.All(
            results.Values.Where(r => r.Test.MethodName is not ("Later" or "Wrong_on_purpose")),
            r => Assert.True(r.Outcome == TestOutcome.Passed, $"{r.Test.DisplayName}: {r.Message}"));
        Assert.Equal(TestOutcome.Skipped, results["BagTests.Later"].Outcome);
        Assert.Equal(TestOutcome.Failed, results["BagTests.Wrong_on_purpose"].Outcome);
        Assert.Equal("Expected: 8\nBut was:  7", results["BagTests.Wrong_on_purpose"].Message);
    }

    [Fact]
    public async Task A_unity_test_plays_frames_and_starts_each_time_with_an_empty_scene()
    {
        var compiled = TestSupport.Compile("""
            using System.Collections;
            using NUnit.Framework;
            using Sharpen.Engine;
            using Sharpen.Engine.TestTools;

            public class Torch : MonoBehaviour
            {
                public int Ticks;

                void Update() => Ticks++;
            }

            public class TorchTests
            {
                [UnityTest]
                public IEnumerator Burns_as_frames_go_by()
                {
                    var torch = new GameObject("Torch").AddComponent<Torch>();
                    var start = Time.frameCount;
                    yield return null;
                    yield return null;
                    Assert.That(Time.frameCount - start, Is.EqualTo(2));
                    Assert.That(torch.Ticks, Is.GreaterThan(0));
                }

                [UnityTest]
                public IEnumerator Starts_with_an_empty_scene()
                {
                    Assert.That(Object.FindObjectsByType<Torch>(FindObjectsSortMode.None), Is.Empty);
                    yield return null;
                }

                [UnityTest]
                public IEnumerator Fails_after_waiting()
                {
                    yield return new WaitForSeconds(1);
                    Assert.That(Time.time, Is.LessThan(0.5f));
                }
            }
            """);

        Assert.True(compiled.Succeeded, string.Join("\n", compiled.Diagnostics.Select(d => d.Message)));
        var session = new ProgramRunner().Start(compiled.Image!, new RunOptions { Tests = compiled.Tests, Interactive = false });

        Assert.Equal(RunState.Completed, await TestSupport.WaitAsync(session));
        var results = session.TestResults.ToDictionary(r => r.Test.MethodName);
        Assert.True(results["Burns_as_frames_go_by"].Outcome == TestOutcome.Passed, results["Burns_as_frames_go_by"].Message);
        Assert.True(results["Starts_with_an_empty_scene"].Outcome == TestOutcome.Passed, results["Starts_with_an_empty_scene"].Message);
        Assert.Equal(TestOutcome.Failed, results["Fails_after_waiting"].Outcome);
        Assert.StartsWith("Expected: less than 0.5", results["Fails_after_waiting"].Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_xunit_test_class_is_disposed_of_even_when_its_test_fails()
    {
        var compiled = TestSupport.Compile("""
            using Xunit;

            public class TorchTests : IDisposable
            {
                public static int PutOut;

                public void Dispose() => PutOut++;

                [Fact]
                public void Fails() => Assert.True(false);

                [Fact]
                public void Was_put_out_after_the_failure() => Assert.Equal(1, PutOut);
            }
            """);

        var session = new ProgramRunner().Start(compiled.Image!, new RunOptions { Tests = compiled.Tests, Interactive = false });

        Assert.Equal(RunState.Completed, await TestSupport.WaitAsync(session));
        Assert.Equal(new[] { TestOutcome.Failed, TestOutcome.Passed }, session.TestResults.Select(r => r.Outcome));
    }
}
