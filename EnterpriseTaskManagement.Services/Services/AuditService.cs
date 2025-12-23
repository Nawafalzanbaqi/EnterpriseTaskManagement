using EnterpriseTaskManagement.Data.Interfaces;
using EnterpriseTaskManagement.Data.Models;
using EnterpriseTaskManagement.Services.Interfaces;
using System.Text.Json;

namespace EnterpriseTaskManagement.Services.Services;

public class AuditService : IAuditService
{
    private readonly IUnitOfWork _unitOfWork;

    public AuditService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task LogAsync(string userId, string userName, string action, string entityType,
        int? entityId, string? entityName, string? oldValues, string? newValues,
        string? description, string? ipAddress)
    {
        var auditLog = new AuditLog
        {
            UserId = userId,
            UserName = userName,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            EntityName = entityName,
            OldValues = oldValues,
            NewValues = newValues,
            Description = description,
            IpAddress = ipAddress,
            Timestamp = DateTime.UtcNow
        };

        await _unitOfWork.AuditLogs.AddAsync(auditLog);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task LogCreateAsync(string userId, string userName, string entityType,
        int entityId, string entityName, object newValues, string? ipAddress = null)
    {
        var newValuesJson = JsonSerializer.Serialize(newValues);
        await LogAsync(userId, userName, "Create", entityType, entityId, entityName,
            null, newValuesJson, $"Created {entityType}: {entityName}", ipAddress);
    }

    public async Task LogUpdateAsync(string userId, string userName, string entityType,
        int entityId, string entityName, object oldValues, object newValues, string? ipAddress = null)
    {
        var oldValuesJson = JsonSerializer.Serialize(oldValues);
        var newValuesJson = JsonSerializer.Serialize(newValues);
        await LogAsync(userId, userName, "Update", entityType, entityId, entityName,
            oldValuesJson, newValuesJson, $"Updated {entityType}: {entityName}", ipAddress);
    }

    public async Task LogDeleteAsync(string userId, string userName, string entityType,
        int entityId, string entityName, string? ipAddress = null)
    {
        await LogAsync(userId, userName, "Delete", entityType, entityId, entityName,
            null, null, $"Deleted {entityType}: {entityName}", ipAddress);
    }

    public async Task LogRestoreAsync(string userId, string userName, string entityType,
        int entityId, string entityName, string? ipAddress = null)
    {
        await LogAsync(userId, userName, "Restore", entityType, entityId, entityName,
            null, null, $"Restored {entityType}: {entityName}", ipAddress);
    }
}
