using System.Security.Cryptography;
using TrainingApp.Common;

namespace TrainingApp.Services;

/// <summary>PBKDF2 (SHA-256) password hashing with a unique random salt per password.</summary>
public class PasswordService : IPasswordService
{
    public (string Hash, string Salt) HashPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException("Password must not be empty.", nameof(password));
        }

        byte[] salt = RandomNumberGenerator.GetBytes(AppConstants.SaltSizeBytes);
        byte[] hash = Derive(password, salt);

        return (Convert.ToBase64String(hash), Convert.ToBase64String(salt));
    }

    public bool Verify(string password, string storedHash, string storedSalt)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash) || string.IsNullOrEmpty(storedSalt))
        {
            return false;
        }

        byte[] salt;
        byte[] expectedHash;

        try
        {
            salt = Convert.FromBase64String(storedSalt);
            expectedHash = Convert.FromBase64String(storedHash);
        }
        catch (FormatException)
        {
            return false; // stored values are damaged, so never let the user in
        }

        byte[] actualHash = Derive(password, salt);

        // Fixed-time comparison: takes the same time whether or not the first bytes match.
        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }

    private static byte[] Derive(string password, byte[] salt)
    {
        return Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            AppConstants.Pbkdf2Iterations,
            HashAlgorithmName.SHA256,
            AppConstants.HashSizeBytes);
    }
}
