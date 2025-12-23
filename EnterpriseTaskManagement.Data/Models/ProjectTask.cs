using System.ComponentModel.DataAnnotations;

namespace EnterpriseTaskManagement.Data.Models;

public class ProjectTask : BaseEntity
{
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [Required]
    public int ProjectId { get; set; }
    public Project? Project { get; set; }

    [Required]
    [StringLength(50)]
    public string Status { get; set; } = "New"; // New, InProgress, Testing, Completed, Blocked

    [Range(0, 100)]
    public int Progress { get; set; } = 0;

    [StringLength(50)]
    public string Priority { get; set; } = "Medium"; // Low, Medium, High, Critical

    public DateTime? DueDate { get; set; }

    public string? AssignedToId { get; set; }
    public ApplicationUser? AssignedTo { get; set; }

    [Range(0, 1000)]
    public decimal? EstimatedHours { get; set; }

    [Range(0, 1000)]
    public decimal? ActualHours { get; set; }
}
