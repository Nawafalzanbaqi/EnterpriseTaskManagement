using System.ComponentModel.DataAnnotations;

namespace EnterpriseTaskManagement.Data.Models;

public class AuditLog
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string UserId { get; set; } = string.Empty;

    [StringLength(200)]
    public string? UserName { get; set; }

    [Required]
    [StringLength(100)]
    public string Action { get; set; } = string.Empty; // Create, Update, Delete, Restore

    [Required]
    [StringLength(100)]
    public string EntityType { get; set; } = string.Empty; // Project, Task, User

    public int? EntityId { get; set; }

    [StringLength(200)]
    public string? EntityName { get; set; }

    public string? OldValues { get; set; } // JSON

    public string? NewValues { get; set; } // JSON
    public string? Changes { get; set; } // JSON of changes (OldValues and NewValues combined)

    [StringLength(500)]
    public string? Description { get; set; }

    [StringLength(50)]
    public string? IpAddress { get; set; }

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
