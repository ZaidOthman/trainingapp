using System.ComponentModel.DataAnnotations;
using TrainingApp.Common;

namespace TrainingApp.Models;

/// <summary>Shape of a user on the pages. The password hash is never exposed here.</summary>
public class UserModel
{
    public int UserID { get; set; }

    [Required(ErrorMessage = "Enter a username.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be 3 to 50 characters.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter the email address.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    // Optional when editing (blank = keep the current password), required when creating.
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = AppConstants.MinPasswordLength,
        ErrorMessage = "Password must be at least 8 characters.")]
    public string? Password { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a role.")]
    [Display(Name = "Role")]
    public int RoleID { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public string? RoleName { get; set; }
}
