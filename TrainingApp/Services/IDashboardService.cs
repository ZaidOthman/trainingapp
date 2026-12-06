using TrainingApp.Models;

namespace TrainingApp.Services;

public interface IDashboardService
{
    Task<DashboardModel> GetSummaryAsync();
}
