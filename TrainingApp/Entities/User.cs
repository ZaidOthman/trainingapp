namespace TrainingApp.Entities;

/// <summary>An application user. The password is never stored, only its salted hash.</summary>
public class User
{
    public int UserID { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string PasswordSalt { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public int RoleID { get; set; }
    public Role? Role { get; set; }
}
