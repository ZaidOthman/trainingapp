namespace TrainingApp.Models;

/// <summary>One menu link shown to the signed-in user.</summary>
public class SidebarItem
{
    public string Title { get; set; } = string.Empty;
    public string ControllerName { get; set; } = string.Empty;
    public string ActionName { get; set; } = "Index";
}
