namespace TrainingApp.Observability;

/// <summary>
/// Collects Service Level Indicators (SLIs) in memory:
/// availability (requests that did not end in HTTP 5xx) and p95 latency of the last samples.
/// One instance is shared by the whole application (registered as a singleton).
/// </summary>
public class RequestMetrics
{
    private const int MaxSamples = 1000;

    private readonly object _lock = new();
    private readonly Queue<double> _latencies = new();
    private long _total;
    private long _serverErrors;

    /// <summary>Called once per finished request.</summary>
    public void Record(int statusCode, double elapsedMs)
    {
        lock (_lock)
        {
            _total++;
            if (statusCode >= 500)
            {
                _serverErrors++;
            }

            _latencies.Enqueue(elapsedMs);
            while (_latencies.Count > MaxSamples)
            {
                _latencies.Dequeue();
            }
        }
    }

    public MetricsSnapshot GetSnapshot()
    {
        lock (_lock)
        {
            double availability = _total == 0
                ? 100.0
                : (double)(_total - _serverErrors) / _total * 100.0;

            double p95 = 0;
            if (_latencies.Count > 0)
            {
                double[] sorted = _latencies.ToArray();
                Array.Sort(sorted);
                int index = (int)Math.Ceiling(0.95 * sorted.Length) - 1;
                p95 = sorted[Math.Max(index, 0)];
            }

            return new MetricsSnapshot(_total, _serverErrors, availability, p95, _latencies.Count);
        }
    }
}

/// <summary>A copy of the numbers at one moment (safe to read without locks).</summary>
public record MetricsSnapshot(
    long TotalRequests,
    long ServerErrors,
    double AvailabilityPercent,
    double P95LatencyMs,
    int SampleCount);
