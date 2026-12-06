namespace TrainingApp.Entities;

/// <summary>A user role such as Admin, Manager or Staff.</summary>
public class Role
{
    public int RoleID { get; set; }
    public string RoleName { get; set; } = string.Empty;

    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<RoleSidebar> RoleSidebars { get; set; } = new List<RoleSidebar>();
}
