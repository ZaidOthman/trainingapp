using TrainingApp.Entities;

namespace TrainingApp.Services;

/// <summary>Checks a username and password against the database.</summary>
public interface IAuthService
{
    /// <summary>Returns the user (with Role loaded) when the credentials are valid and the account is active; otherwise null.</summary>
    Task<User?> ValidateCredentialsAsync(string username, string password);
}
