namespace TrainingApp.Entities;

public class Employee
{
    public int EmployeeID { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }

    public int GenderID { get; set; }
    public Gender? Gender { get; set; }
}
