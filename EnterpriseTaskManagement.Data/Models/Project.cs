using System.ComponentModel.DataAnnotations;

namespace EnterpriseTaskManagement.Data.Models;

public class Project : BaseEntity
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    [Required]
    [StringLength(50)]
    public string Status { get; set; } = "Active"; // Active, Completed, OnHold, Cancelled

    [Range(0, 100)]
    public int Progress { get; set; } = 0;

    [StringLength(50)]
    public string? Priority { get; set; } // Low, Medium, High, Critical

    public string? ManagerId { get; set; }
    public ApplicationUser? Manager { get; set; }

    public ICollection<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
}
