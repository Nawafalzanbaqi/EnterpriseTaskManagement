namespace EnterpriseTaskManagement.Services.ViewModels;

public class DashboardViewModel
{
    public int TotalProjects { get; set; }
    public int ActiveProjects { get; set; }
    public int TotalTasks { get; set; }
    public int MyTasks { get; set; }
    public Dictionary<string, int> TaskStatusCounts { get; set; } = new();
}
