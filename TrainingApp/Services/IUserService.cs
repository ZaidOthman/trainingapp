using TrainingApp.Entities;

namespace TrainingApp.Services;

public interface IUserService
{
    Task<List<User>> GetAllAsync();
    Task<User?> GetByIdAsync(int id);
    Task<List<Role>> GetRolesAsync();

    /// <summary>Creates a user. The plain password is hashed here and never stored.</summary>
    Task CreateAsync(User user, string password);

    /// <summary>Updates a user. A blank newPassword keeps the current password.</summary>
    Task UpdateAsync(User user, string? newPassword);

    /// <summary>Deletes a user. A user cannot delete the account they are signed in with.</summary>
    Task DeleteAsync(int id, int currentUserId);
}
