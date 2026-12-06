using Microsoft.EntityFrameworkCore;
using TrainingApp.Common;
using TrainingApp.Data;
using TrainingApp.Models;

namespace TrainingApp.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _db;

    public DashboardService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<DashboardModel> GetSummaryAsync()
    {
        // Queries run one after another because a DbContext cannot run two at the same time.
        return new DashboardModel
        {
            ProductCount = await _db.Products.CountAsync(),
            EmployeeCount = await _db.Employees.CountAsync(),
            UserCount = await _db.Users.CountAsync(),
            LowStockCount = await _db.Products.CountAsync(p => p.Quantity < AppConstants.LowStockThreshold),
            InventoryValue = await _db.Products.SumAsync(p => p.Price * p.Quantity)
        };
    }
}
