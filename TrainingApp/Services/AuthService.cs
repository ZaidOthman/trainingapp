using Microsoft.EntityFrameworkCore;
using TrainingApp.Data;
using TrainingApp.Entities;

namespace TrainingApp.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IPasswordService _passwords;

    public AuthService(AppDbContext db, IPasswordService passwords)
    {
        _db = db;
        _passwords = passwords;
    }

    public async Task<User?> ValidateCredentialsAsync(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
        {
            return null;
        }

        string cleanUsername = username.Trim();

        User? user = await _db.Users
            .AsNoTracking()
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Username == cleanUsername);

        if (user is null || !user.IsActive)
        {
            return null;
        }

        return _passwords.Verify(password, user.PasswordHash, user.PasswordSalt) ? user : null;
    }
}
