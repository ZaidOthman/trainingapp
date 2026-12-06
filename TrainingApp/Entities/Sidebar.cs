namespace TrainingApp.Entities;

/// <summary>One menu link that can appear in the sidebar.</summary>
public class Sidebar
{
    public int SidebarID { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ControllerName { get; set; } = string.Empty;
    public string ActionName { get; set; } = "Index";
    public int DisplayOrder { get; set; }

    public ICollection<RoleSidebar> RoleSidebars { get; set; } = new List<RoleSidebar>();
}
