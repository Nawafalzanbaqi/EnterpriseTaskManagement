using System.ComponentModel.DataAnnotations;

namespace EnterpriseTaskManagement.Services.ViewModels;

public class TaskViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Task title is required")]
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Project is required")]
    public int ProjectId { get; set; }
    public string? ProjectName { get; set; }

    [Required(ErrorMessage = "Status is required")]
    public string Status { get; set; } = "New";

    [Range(0, 100, ErrorMessage = "Progress must be between 0 and 100")]
    public int Progress { get; set; } = 0;

    [Required(ErrorMessage = "Priority is required")]
    public string Priority { get; set; } = "Medium";

    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }

    public string? AssignedToId { get; set; }
    public string? AssignedToName { get; set; }

    [Range(0, 1000, ErrorMessage = "Estimated hours must be between 0 and 1000")]
    public decimal? EstimatedHours { get; set; }

    [Range(0, 1000, ErrorMessage = "Actual hours must be between 0 and 1000")]
    public decimal? ActualHours { get; set; }

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
}

public class CreateTaskViewModel
{
    [Required(ErrorMessage = "Task title is required")]
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Project is required")]
    public int ProjectId { get; set; }

    [Required(ErrorMessage = "Status is required")]
    public string Status { get; set; } = "New";

    [Required(ErrorMessage = "Priority is required")]
    public string Priority { get; set; } = "Medium";

    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }

    public string? AssignedToId { get; set; }

    [Range(0, 1000, ErrorMessage = "Estimated hours must be between 0 and 1000")]
    public decimal? EstimatedHours { get; set; }
}

public class UpdateTaskViewModel : CreateTaskViewModel
{
    public int Id { get; set; }

    [Range(0, 100, ErrorMessage = "Progress must be between 0 and 100")]
    public int Progress { get; set; } = 0;

    [Range(0, 1000, ErrorMessage = "Actual hours must be between 0 and 1000")]
    public decimal? ActualHours { get; set; }
}

public class UpdateTaskStatusViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Status is required")]
    public string Status { get; set; } = string.Empty;

    [Range(0, 100, ErrorMessage = "Progress must be between 0 and 100")]
    public int Progress { get; set; }
}
