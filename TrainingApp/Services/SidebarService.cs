using Microsoft.EntityFrameworkCore;
using TrainingApp.Data;
using TrainingApp.Models;

namespace TrainingApp.Services;

public class SidebarService : ISidebarService
{
    private readonly AppDbContext _db;

    public SidebarService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<SidebarItem>> GetForRoleAsync(int roleId)
    {
        return await _db.Sidebars
            .AsNoTracking()
            .Where(s => s.RoleSidebars.Any(rs => rs.RoleID == roleId))
            .OrderBy(s => s.DisplayOrder)
            .Select(s => new SidebarItem
            {
                Title = s.Title,
                ControllerName = s.ControllerName,
                ActionName = s.ActionName
            })
            .ToListAsync();
    }

    public async Task<bool> IsAllowedAsync(int roleId, string controllerName)
    {
        return await _db.Sidebars.AnyAsync(s =>
            s.ControllerName == controllerName &&
            s.RoleSidebars.Any(rs => rs.RoleID == roleId));
    }
}
