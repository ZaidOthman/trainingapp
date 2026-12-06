namespace TrainingApp.Services;

/// <summary>Creates and checks salted password hashes.</summary>
public interface IPasswordService
{
    /// <summary>Hashes a password with a new random salt. Returns both values as Base64 text.</summary>
    (string Hash, string Salt) HashPassword(string password);

    /// <summary>Returns true when the password matches the stored hash and salt.</summary>
    bool Verify(string password, string storedHash, string storedSalt);
}
