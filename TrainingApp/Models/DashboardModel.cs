namespace TrainingApp.Models;

/// <summary>Numbers shown on the dashboard page.</summary>
public class DashboardModel
{
    public int ProductCount { get; set; }
    public int EmployeeCount { get; set; }
    public int UserCount { get; set; }
    public int LowStockCount { get; set; }
    public decimal InventoryValue { get; set; }
}
