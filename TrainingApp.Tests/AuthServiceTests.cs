using TrainingApp.Services;

namespace TrainingApp.Tests;

public class AuthServiceTests
{
    [Fact]
    public async Task ValidateCredentials_CorrectLogin_ReturnsUserWithRole()
    {
        using var db = await TestDb.CreateSeededAsync();
        var auth = new AuthService(db, new PasswordService());

        var user = await auth.ValidateCredentialsAsync("admin", "Admin@123");

        Assert.NotNull(user);
        Assert.Equal("Admin", user!.Role!.RoleName);
    }

    [Fact]
    public async Task ValidateCredentials_WrongPassword_ReturnsNull()
    {
        using var db = await TestDb.CreateSeededAsync();
        var auth = new AuthService(db, new PasswordService());

        Assert.Null(await auth.ValidateCredentialsAsync("admin", "wrong-password"));
    }

    [Fact]
    public async Task ValidateCredentials_UnknownUser_ReturnsNull()
    {
        using var db = await TestDb.CreateSeededAsync();
        var auth = new AuthService(db, new PasswordService());

        Assert.Null(await auth.ValidateCredentialsAsync("nobody", "Admin@123"));
    }

    [Fact]
    public async Task ValidateCredentials_DisabledUser_ReturnsNull()
    {
        using var db = await TestDb.CreateSeededAsync();
        var staff = db.Users.Single(u => u.Username == "staff");
        staff.IsActive = false;
        await db.SaveChangesAsync();
        var auth = new AuthService(db, new PasswordService());

        Assert.Null(await auth.ValidateCredentialsAsync("staff", "Staff@123"));
    }

    [Fact]
    public async Task ValidateCredentials_BlankInput_ReturnsNull()
    {
        using var db = await TestDb.CreateSeededAsync();
        var auth = new AuthService(db, new PasswordService());

        Assert.Null(await auth.ValidateCredentialsAsync("", ""));
    }
}
