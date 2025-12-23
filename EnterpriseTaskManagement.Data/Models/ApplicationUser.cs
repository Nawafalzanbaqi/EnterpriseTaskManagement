using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace EnterpriseTaskManagement.Data.Models;

public class ApplicationUser : IdentityUser
{
    [StringLength(100)]
    public string? FirstName { get; set; }

    [StringLength(100)]
    public string? LastName { get; set; }

    public string FullName => $"{FirstName} {LastName}".Trim();

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? LastLoginAt { get; set; }

    [StringLength(50)]
    public string? Theme { get; set; } = "light"; // light, dark

    public ICollection<Project> ManagedProjects { get; set; } = new List<Project>();
    public ICollection<ProjectTask> AssignedTasks { get; set; } = new List<ProjectTask>();
}
