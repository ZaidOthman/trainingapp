using Microsoft.EntityFrameworkCore;
using TrainingApp.Common;
using TrainingApp.Data;
using TrainingApp.Entities;

namespace TrainingApp.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _db;
    private readonly IPasswordService _passwords;
    private readonly ILogger<UserService> _logger;

    public UserService(AppDbContext db, IPasswordService passwords, ILogger<UserService> logger)
    {
        _db = db;
        _passwords = passwords;
        _logger = logger;
    }

    public async Task<List<User>> GetAllAsync()
    {
        return await _db.Users
            .AsNoTracking()
            .Include(u => u.Role)
            .OrderBy(u => u.Username)
            .ToListAsync();
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _db.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.UserID == id);
    }

    public async Task<List<Role>> GetRolesAsync()
    {
        return await _db.Roles.AsNoTracking().OrderBy(r => r.RoleName).ToListAsync();
    }

    public async Task CreateAsync(User user, string password)
    {
        EnsurePasswordIsValid(password);
        await ValidateAsync(user);

        var (hash, salt) = _passwords.HashPassword(password);
        user.PasswordHash = hash;
        user.PasswordSalt = salt;

        _db.Users.Add(user);
        await SaveHelper.SaveAsync(_db, _logger, "The user could not be saved.");
    }

    public async Task UpdateAsync(User user, string? newPassword)
    {
        await ValidateAsync(user);

        if (!string.IsNullOrWhiteSpace(newPassword))
        {
            EnsurePasswordIsValid(newPassword);
            var (hash, salt) = _passwords.HashPassword(newPassword);
            user.PasswordHash = hash;
            user.PasswordSalt = salt;
        }

        if (_db.Entry(user).State == EntityState.Detached)
        {
            _db.Users.Update(user);
        }

        await SaveHelper.SaveAsync(_db, _logger, "The user could not be updated.");
    }

    public async Task DeleteAsync(int id, int currentUserId)
    {
        if (id == currentUserId)
        {
            throw new BusinessRuleException("You cannot delete the account you are signed in with.");
        }

        User? user = await _db.Users.FindAsync(id);
        if (user is null)
        {
            throw new BusinessRuleException("The user no longer exists.");
        }

        _db.Users.Remove(user);
        await SaveHelper.SaveAsync(_db, _logger, "The user could not be deleted.");
    }

    private static void EnsurePasswordIsValid(string? password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new BusinessRuleException("A password is required.");
        }

        if (password.Length < AppConstants.MinPasswordLength)
        {
            throw new BusinessRuleException(
                $"Password must be at least {AppConstants.MinPasswordLength} characters.");
        }
    }

    private async Task ValidateAsync(User user)
    {
        user.Username = user.Username.Trim();
        user.Email = user.Email.Trim();

        bool usernameTaken = await _db.Users.AnyAsync(u =>
            u.Username == user.Username && u.UserID != user.UserID);
        if (usernameTaken)
        {
            throw new BusinessRuleException("This username is already taken.");
        }

        bool emailTaken = await _db.Users.AnyAsync(u =>
            u.Email == user.Email && u.UserID != user.UserID);
        if (emailTaken)
        {
            throw new BusinessRuleException("This email is already used by another user.");
        }

        bool roleExists = await _db.Roles.AnyAsync(r => r.RoleID == user.RoleID);
        if (!roleExists)
        {
            throw new BusinessRuleException("The selected role does not exist.");
        }
    }
}
