using System.ComponentModel.DataAnnotations;

namespace TrainingApp.Models;

/// <summary>Shape of an employee on the pages (with validation rules).</summary>
public class EmployeeModel
{
    public int EmployeeID { get; set; }

    [Required(ErrorMessage = "Enter the full name.")]
    [StringLength(100)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter the email address.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    [Display(Name = "Hire date")]
    public DateTime HireDate { get; set; } = DateTime.Today;

    [Range(1, int.MaxValue, ErrorMessage = "Select a gender.")]
    [Display(Name = "Gender")]
    public int GenderID { get; set; }

    public string? GenderName { get; set; }
}
