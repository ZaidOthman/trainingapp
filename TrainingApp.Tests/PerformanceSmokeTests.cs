using System.Diagnostics;

namespace TrainingApp.Tests;

/// <summary>
/// A small, fast performance check that runs with every build. The real load test is
/// scripts/load_test.py (run against the running app or the Docker container).
/// The limit is deliberately generous so the test does not fail on a slow laptop or CI machine.
/// </summary>
public class PerformanceSmokeTests : IClassFixture<AppFactory>
{
    private readonly AppFactory _factory;

    public PerformanceSmokeTests(AppFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task LoginPage_P95Latency_IsUnderBudget()
    {
        var client = _factory.CreateBrowserLikeClient();
        await client.GetAsync("/Account/Login");          // warm-up (first request compiles things)

        var times = new List<double>();
        for (int i = 0; i < 100; i++)
        {
            var stopwatch = Stopwatch.StartNew();
            var response = await client.GetAsync("/Account/Login");
            stopwatch.Stop();

            Assert.True(response.IsSuccessStatusCode);
            times.Add(stopwatch.Elapsed.TotalMilliseconds);
        }

        times.Sort();
        double p95 = times[(int)Math.Ceiling(0.95 * times.Count) - 1];

        Assert.True(p95 < 500, $"p95 latency was {p95:F1} ms (budget 500 ms).");
    }
}
