namespace TrainingApp.Common;

/// <summary>
/// Central place for fixed values, so no "magic numbers" are scattered through the code.
/// </summary>
public static class AppConstants
{
    // Password hashing (PBKDF2)
    public const int SaltSizeBytes = 16;
    public const int HashSizeBytes = 32;
    public const int Pbkdf2Iterations = 210_000;
    public const int MinPasswordLength = 8;

    // Authentication cookie
    public const int SessionMinutes = 30;
    public const string RoleIdClaim = "RoleId";

    // Configuration
    public const string ConnectionStringName = "TrainingDb";

    // Business rule: a product is "low stock" when its quantity is below this value
    public const int LowStockThreshold = 10;

    // Service level objectives (SLOs): the targets for the SLIs measured by RequestMetrics
    public const double SloAvailabilityPercent = 99.5;   // share of requests that must NOT end in HTTP 5xx
    public const double SloP95LatencyMs = 500;           // 95% of requests must finish faster than this
}
