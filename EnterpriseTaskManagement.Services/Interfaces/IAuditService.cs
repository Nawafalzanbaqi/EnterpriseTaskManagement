namespace EnterpriseTaskManagement.Services.Interfaces;

public interface IAuditService
{
    Task LogAsync(string userId, string userName, string action, string entityType, 
        int? entityId, string? entityName, string? oldValues, string? newValues, 
        string? description, string? ipAddress);
    
    Task LogCreateAsync(string userId, string userName, string entityType, 
        int entityId, string entityName, object newValues, string? ipAddress = null);
    
    Task LogUpdateAsync(string userId, string userName, string entityType, 
        int entityId, string entityName, object oldValues, object newValues, string? ipAddress = null);
    
    Task LogDeleteAsync(string userId, string userName, string entityType, 
        int entityId, string entityName, string? ipAddress = null);
    
    Task LogRestoreAsync(string userId, string userName, string entityType, 
        int entityId, string entityName, string? ipAddress = null);
}
