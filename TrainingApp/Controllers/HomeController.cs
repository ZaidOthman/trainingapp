using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainingApp.Services;

namespace TrainingApp.Controllers;

/// <summary>Dashboard and the shared error page.</summary>
public class HomeController : BaseController
{
    private readonly IDashboardService _dashboard;

    public HomeController(IDashboardService dashboard)
    {
        _dashboard = dashboard;
    }

    // Every signed-in user may open the dashboard, so no Role_Sidebar check here.
    protected override bool RequiresSidebarPermission => false;

    public async Task<IActionResult> Index()
    {
        var summary = await _dashboard.GetSummaryAsync();
        return View(summary);
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
}
