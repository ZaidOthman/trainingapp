using TrainingApp.Services;

namespace TrainingApp.Tests;

public class DashboardServiceTests
{
    [Fact]
    public async Task GetSummary_SeededData_CountsAndLowStockAreCorrect()
    {
        using var db = await TestDb.CreateSeededAsync();
        var service = new DashboardService(db);

        var summary = await service.GetSummaryAsync();

        Assert.Equal(6, summary.ProductCount);
        Assert.Equal(2, summary.EmployeeCount);
        Assert.Equal(3, summary.UserCount);
        Assert.Equal(3, summary.LowStockCount); // A4 Paper Box (6), Office Chair (4) and Standing Desk (9) are under 10
    }

    [Fact]
    public async Task GetSummary_EmptyDatabase_ReturnsZeros()
    {
        using var db = TestDb.CreateEmpty();
        var service = new DashboardService(db);

        var summary = await service.GetSummaryAsync();

        Assert.Equal(0, summary.ProductCount);
        Assert.Equal(0m, summary.InventoryValue);
    }
}
