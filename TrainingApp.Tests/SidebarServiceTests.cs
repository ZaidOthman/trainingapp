using TrainingApp.Services;

namespace TrainingApp.Tests;

public class SidebarServiceTests
{
    [Fact]
    public async Task GetForRole_Admin_SeesAllFourLinksInOrder()
    {
        using var db = await TestDb.CreateSeededAsync();
        int adminId = db.Roles.Single(r => r.RoleName == "Admin").RoleID;
        var service = new SidebarService(db);

        var items = await service.GetForRoleAsync(adminId);

        Assert.Equal(new[] { "Dashboard", "Products", "Employees", "Users" }, items.Select(i => i.Title).ToArray());
    }

    [Fact]
    public async Task GetForRole_Staff_SeesOnlyDashboardAndProducts()
    {
        using var db = await TestDb.CreateSeededAsync();
        int staffId = db.Roles.Single(r => r.RoleName == "Staff").RoleID;
        var service = new SidebarService(db);

        var items = await service.GetForRoleAsync(staffId);

        Assert.Equal(new[] { "Dashboard", "Products" }, items.Select(i => i.Title).ToArray());
    }

    [Fact]
    public async Task IsAllowed_StaffOpeningUsers_IsFalse()
    {
        using var db = await TestDb.CreateSeededAsync();
        int staffId = db.Roles.Single(r => r.RoleName == "Staff").RoleID;
        var service = new SidebarService(db);

        Assert.False(await service.IsAllowedAsync(staffId, "Users"));
    }

    [Fact]
    public async Task IsAllowed_AdminOpeningUsers_IsTrue()
    {
        using var db = await TestDb.CreateSeededAsync();
        int adminId = db.Roles.Single(r => r.RoleName == "Admin").RoleID;
        var service = new SidebarService(db);

        Assert.True(await service.IsAllowedAsync(adminId, "Users"));
    }

    [Fact]
    public async Task GetForRole_UnknownRole_ReturnsEmptyList()
    {
        using var db = await TestDb.CreateSeededAsync();
        var service = new SidebarService(db);

        var items = await service.GetForRoleAsync(9999);

        Assert.Empty(items);
    }
}
