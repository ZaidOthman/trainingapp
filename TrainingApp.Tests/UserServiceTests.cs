using Microsoft.Extensions.Logging.Abstractions;
using TrainingApp.Common;
using TrainingApp.Entities;
using TrainingApp.Services;

namespace TrainingApp.Tests;

public class UserServiceTests
{
    private static UserService CreateService(TrainingApp.Data.AppDbContext db) =>
        new(db, new PasswordService(), NullLogger<UserService>.Instance);

    private static User NewUser(int roleId, string username = "newuser", string email = "new@gcesoft.test") =>
        new() { Username = username, Email = email, RoleID = roleId, IsActive = true };

    [Fact]
    public async Task Create_ValidUser_CanThenSignIn()
    {
        using var db = await TestDb.CreateSeededAsync();
        int staffRoleId = db.Roles.Single(r => r.RoleName == "Staff").RoleID;
        var service = CreateService(db);

        await service.CreateAsync(NewUser(staffRoleId), "Valid@123");

        var auth = new AuthService(db, new PasswordService());
        Assert.NotNull(await auth.ValidateCredentialsAsync("newuser", "Valid@123"));
    }

    [Fact]
    public async Task Create_StoresHashNotPlainPassword()
    {
        using var db = await TestDb.CreateSeededAsync();
        int staffRoleId = db.Roles.Single(r => r.RoleName == "Staff").RoleID;
        var service = CreateService(db);

        await service.CreateAsync(NewUser(staffRoleId), "Valid@123");

        var saved = db.Users.Single(u => u.Username == "newuser");
        Assert.NotEqual("Valid@123", saved.PasswordHash);
        Assert.False(string.IsNullOrEmpty(saved.PasswordSalt));
    }

    [Fact]
    public async Task Create_DuplicateUsername_Throws()
    {
        using var db = await TestDb.CreateSeededAsync();
        int staffRoleId = db.Roles.Single(r => r.RoleName == "Staff").RoleID;
        var service = CreateService(db);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            service.CreateAsync(NewUser(staffRoleId, username: "admin"), "Valid@123"));
    }

    [Fact]
    public async Task Create_ShortPassword_Throws()
    {
        using var db = await TestDb.CreateSeededAsync();
        int staffRoleId = db.Roles.Single(r => r.RoleName == "Staff").RoleID;
        var service = CreateService(db);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            service.CreateAsync(NewUser(staffRoleId), "123"));
    }

    [Fact]
    public async Task Update_BlankPassword_KeepsOldPassword()
    {
        using var db = await TestDb.CreateSeededAsync();
        var service = CreateService(db);
        var staff = db.Users.Single(u => u.Username == "staff");
        staff.Email = "staff.new@gcesoft.test";

        await service.UpdateAsync(staff, "");

        var auth = new AuthService(db, new PasswordService());
        Assert.NotNull(await auth.ValidateCredentialsAsync("staff", "Staff@123"));
    }

    [Fact]
    public async Task Update_NewPassword_ReplacesOldPassword()
    {
        using var db = await TestDb.CreateSeededAsync();
        var service = CreateService(db);
        var staff = db.Users.Single(u => u.Username == "staff");

        await service.UpdateAsync(staff, "Changed@456");

        var auth = new AuthService(db, new PasswordService());
        Assert.Null(await auth.ValidateCredentialsAsync("staff", "Staff@123"));
        Assert.NotNull(await auth.ValidateCredentialsAsync("staff", "Changed@456"));
    }

    [Fact]
    public async Task Delete_OwnAccount_Throws()
    {
        using var db = await TestDb.CreateSeededAsync();
        var service = CreateService(db);
        int adminId = db.Users.Single(u => u.Username == "admin").UserID;

        await Assert.ThrowsAsync<BusinessRuleException>(() => service.DeleteAsync(adminId, adminId));
    }

    [Fact]
    public async Task Delete_AnotherUser_RemovesThem()
    {
        using var db = await TestDb.CreateSeededAsync();
        var service = CreateService(db);
        int adminId = db.Users.Single(u => u.Username == "admin").UserID;
        int staffId = db.Users.Single(u => u.Username == "staff").UserID;

        await service.DeleteAsync(staffId, adminId);

        Assert.False(db.Users.Any(u => u.Username == "staff"));
    }
}
