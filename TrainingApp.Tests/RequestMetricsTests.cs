using TrainingApp.Observability;

namespace TrainingApp.Tests;

public class RequestMetricsTests
{
    [Fact]
    public void EmptyMetrics_AreHealthy()
    {
        var snapshot = new RequestMetrics().GetSnapshot();

        Assert.Equal(0, snapshot.TotalRequests);
        Assert.Equal(100.0, snapshot.AvailabilityPercent);
        Assert.Equal(0, snapshot.P95LatencyMs);
    }

    [Fact]
    public void ServerErrors_LowerAvailability()
    {
        var metrics = new RequestMetrics();
        for (int i = 0; i < 99; i++) metrics.Record(200, 10);
        metrics.Record(500, 10);

        var snapshot = metrics.GetSnapshot();

        Assert.Equal(100, snapshot.TotalRequests);
        Assert.Equal(1, snapshot.ServerErrors);
        Assert.Equal(99.0, snapshot.AvailabilityPercent, 1);
    }

    [Fact]
    public void ClientErrors_DoNotCountAsFailures()
    {
        var metrics = new RequestMetrics();
        metrics.Record(404, 5);
        metrics.Record(302, 5);
        metrics.Record(403, 5);

        Assert.Equal(0, metrics.GetSnapshot().ServerErrors);
        Assert.Equal(100.0, metrics.GetSnapshot().AvailabilityPercent);
    }

    [Fact]
    public void P95Latency_IsCalculatedFromSamples()
    {
        var metrics = new RequestMetrics();
        for (int ms = 1; ms <= 100; ms++) metrics.Record(200, ms);

        Assert.Equal(95, metrics.GetSnapshot().P95LatencyMs);
    }

    [Fact]
    public void Samples_AreLimited_ButTotalKeepsCounting()
    {
        var metrics = new RequestMetrics();
        for (int i = 0; i < 1500; i++) metrics.Record(200, 1);

        var snapshot = metrics.GetSnapshot();

        Assert.Equal(1500, snapshot.TotalRequests);
        Assert.Equal(1000, snapshot.SampleCount);
    }
}
