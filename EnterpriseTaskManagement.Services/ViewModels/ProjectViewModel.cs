using System.ComponentModel.DataAnnotations;

namespace EnterpriseTaskManagement.Services.ViewModels;

public class ProjectViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Project name is required")]
    [StringLength(200, ErrorMessage = "Name cannot exceed 200 characters")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Start date is required")]
    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    public DateTime? EndDate { get; set; }

    [Required(ErrorMessage = "Status is required")]
    public string Status { get; set; } = "Active";

    [Range(0, 100, ErrorMessage = "Progress must be between 0 and 100")]
    public int Progress { get; set; } = 0;

    public string? Priority { get; set; } = "Medium";

    public string? ManagerId { get; set; }
    public string? ManagerName { get; set; }

    public int TaskCount { get; set; }
    public int CompletedTaskCount { get; set; }

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    
    // Soft Delete Properties
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
}

public class CreateProjectViewModel
{
    [Required(ErrorMessage = "Project name is required")]
    [StringLength(200, ErrorMessage = "Name cannot exceed 200 characters")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Start date is required")]
    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    public DateTime? EndDate { get; set; }

    [Required(ErrorMessage = "Status is required")]
    public string Status { get; set; } = "Active";

    public string? Priority { get; set; } = "Medium";

    public string? ManagerId { get; set; }
}

public class UpdateProjectViewModel : CreateProjectViewModel
{
    public int Id { get; set; }

    [Range(0, 100, ErrorMessage = "Progress must be between 0 and 100")]
    public int Progress { get; set; } = 0;
}
