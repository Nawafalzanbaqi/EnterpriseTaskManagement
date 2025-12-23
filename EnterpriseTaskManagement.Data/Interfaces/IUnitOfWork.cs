using EnterpriseTaskManagement.Data.Models;

namespace EnterpriseTaskManagement.Data.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<Project> Projects { get; }
    IRepository<ProjectTask> Tasks { get; }
    IRepository<AuditLog> AuditLogs { get; }
    IRepository<ApplicationUser> Users { get; }
    
    Task<int> SaveChangesAsync();
    int SaveChanges();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
