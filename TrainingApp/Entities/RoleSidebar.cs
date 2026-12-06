namespace TrainingApp.Entities;

/// <summary>
/// Junction table (many-to-many) between Role and Sidebar.
/// Its composite key (RoleID + SidebarID) is configured in AppDbContext with the Fluent API.
/// </summary>
public class RoleSidebar
{
    public int RoleID { get; set; }
    public int SidebarID { get; set; }

    public Role? Role { get; set; }
    public Sidebar? Sidebar { get; set; }
}
