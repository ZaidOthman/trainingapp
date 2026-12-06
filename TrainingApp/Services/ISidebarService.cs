using TrainingApp.Models;

namespace TrainingApp.Services;

/// <summary>Reads the Role_Sidebar table to decide what each role may see.</summary>
public interface ISidebarService
{
    /// <summary>Menu links for a role, in display order.</summary>
    Task<IReadOnlyList<SidebarItem>> GetForRoleAsync(int roleId);

    /// <summary>True when the role has a menu link pointing to this controller.</summary>
    Task<bool> IsAllowedAsync(int roleId, string controllerName);
}
