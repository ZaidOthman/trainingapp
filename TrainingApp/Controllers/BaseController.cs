using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TrainingApp.Common;
using TrainingApp.Services;

namespace TrainingApp.Controllers;

/// <summary>
/// Parent of every page controller. It does two jobs:
/// 1) [Authorize] - the user must be signed in.
/// 2) Before each action runs, it checks the Role_Sidebar table: if the user's role has no
///    menu link for this controller, the user is sent to the "Access denied" page.
///    (Hiding a menu link is not enough - someone could type the address by hand.)
/// </summary>
[Authorize]
public abstract class BaseController : Controller
{
    /// <summary>Pages such as the dashboard can switch the role check off.</summary>
    protected virtual bool RequiresSidebarPermission => true;

    protected int CurrentUserId =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int id) ? id : 0;

    protected int CurrentRoleId =>
        int.TryParse(User.FindFirstValue(AppConstants.RoleIdClaim), out int id) ? id : 0;

    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (RequiresSidebarPermission)
        {
            string controllerName = context.RouteData.Values["controller"]?.ToString() ?? string.Empty;
            var sidebar = context.HttpContext.RequestServices.GetRequiredService<ISidebarService>();

            bool allowed = await sidebar.IsAllowedAsync(CurrentRoleId, controllerName);
            if (!allowed)
            {
                context.Result = RedirectToAction("AccessDenied", "Account");
                return;
            }
        }

        await next();
    }
}
