using EnterpriseTaskManagement.Data;
using EnterpriseTaskManagement.Data.Interfaces;
using EnterpriseTaskManagement.Data.Models;
using EnterpriseTaskManagement.Services.Interfaces;
using EnterpriseTaskManagement.Services.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseTaskManagement.Services.Services;

public class TaskService : ITaskService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;
    private readonly ApplicationDbContext _context;

    public TaskService(IUnitOfWork unitOfWork, IAuditService auditService, ApplicationDbContext context)
    {
        _unitOfWork = unitOfWork;
        _auditService = auditService;
        _context = context;
    }

    public async Task<IEnumerable<TaskViewModel>> GetAllTasksAsync(bool includeDeleted = false)
    {
        var query = _context.ProjectTasks
            .Include(t => t.Project)
            .Include(t => t.AssignedTo)
            .AsQueryable();

        if (includeDeleted)
        {
            query = query.IgnoreQueryFilters();
        }

        var tasks = await query.ToListAsync();

        return tasks.Select(t => MapToViewModel(t));
    }

    public async Task<TaskViewModel?> GetTaskByIdAsync(int id, bool includeDeleted = false)
    {
        var query = _context.ProjectTasks
            .Include(t => t.Project)
            .Include(t => t.AssignedTo)
            .AsQueryable();

        if (includeDeleted)
        {
            query = query.IgnoreQueryFilters();
        }

        var task = await query.FirstOrDefaultAsync(t => t.Id == id);

        return task != null ? MapToViewModel(task) : null;
    }

    public async Task<IEnumerable<TaskViewModel>> GetTasksByProjectAsync(int projectId)
    {
        var tasks = await _context.ProjectTasks
            .Include(t => t.Project)
            .Include(t => t.AssignedTo)
            .Where(t => t.ProjectId == projectId)
            .ToListAsync();

        return tasks.Select(t => MapToViewModel(t));
    }

    public async Task<IEnumerable<TaskViewModel>> GetTasksByUserAsync(string userId)
    {
        var tasks = await _context.ProjectTasks
            .Include(t => t.Project)
            .Include(t => t.AssignedTo)
            .Where(t => t.AssignedToId == userId)
            .ToListAsync();

        return tasks.Select(t => MapToViewModel(t));
    }

    public async Task<TaskViewModel> CreateTaskAsync(CreateTaskViewModel model, string userId, string userName)
    {
        var task = new ProjectTask
        {
            Title = model.Title,
            Description = model.Description,
            ProjectId = model.ProjectId,
            Status = model.Status,
            Priority = model.Priority,
            DueDate = model.DueDate,
            AssignedToId = model.AssignedToId,
            EstimatedHours = model.EstimatedHours,
            CreatedBy = userId
        };

        await _unitOfWork.Tasks.AddAsync(task);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogCreateAsync(userId, userName, "Task", task.Id, task.Title, model);

        return (await GetTaskByIdAsync(task.Id))!;
    }

    public async Task<bool> UpdateTaskAsync(UpdateTaskViewModel model, string userId, string userName)
    {
        var task = await _context.ProjectTasks
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.Id == model.Id);

        if (task == null || task.IsDeleted)
            return false;

        var oldValues = new
        {
            task.Title,
            task.Description,
            task.ProjectId,
            task.Status,
            task.Progress,
            task.Priority,
            task.DueDate,
            task.AssignedToId,
            task.EstimatedHours,
            task.ActualHours
        };

        task.Title = model.Title;
        task.Description = model.Description;
        task.ProjectId = model.ProjectId;
        task.Status = model.Status;
        task.Progress = model.Progress;
        task.Priority = model.Priority;
        task.DueDate = model.DueDate;
        task.AssignedToId = model.AssignedToId;
        task.EstimatedHours = model.EstimatedHours;
        task.ActualHours = model.ActualHours;
        task.UpdatedBy = userId;

        _unitOfWork.Tasks.Update(task);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogUpdateAsync(userId, userName, "Task", task.Id, task.Title, oldValues, model);

        return true;
    }

    public async Task<bool> UpdateTaskStatusAsync(UpdateTaskStatusViewModel model, string userId, string userName)
    {
        var task = await _context.ProjectTasks
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.Id == model.Id);

        if (task == null || task.IsDeleted)
            return false;

        var oldValues = new { task.Status, task.Progress };

        task.Status = model.Status;
        task.Progress = model.Progress;
        task.UpdatedBy = userId;

        _unitOfWork.Tasks.Update(task);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogUpdateAsync(userId, userName, "Task", task.Id, task.Title, oldValues, model);

        return true;
    }

    public async Task<bool> DeleteTaskAsync(int id, string userId, string userName)
    {
        var task = await _context.ProjectTasks
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task == null || task.IsDeleted)
            return false;

        task.IsDeleted = true;
        task.DeletedAt = DateTime.UtcNow;
        task.DeletedBy = userId;

        _unitOfWork.Tasks.Update(task);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogDeleteAsync(userId, userName, "Task", task.Id, task.Title);

        return true;
    }

    public async Task<bool> RestoreTaskAsync(int id, string userId, string userName)
    {
        var task = await _context.ProjectTasks
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task == null || !task.IsDeleted)
            return false;

        task.IsDeleted = false;
        task.DeletedAt = null;
        task.DeletedBy = null;

        _unitOfWork.Tasks.Update(task);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogRestoreAsync(userId, userName, "Task", task.Id, task.Title);

        return true;
    }

    public async Task<bool> BulkDeleteTasksAsync(int[] taskIds, string userId, string userName)
    {
        var tasks = await _context.ProjectTasks
            .IgnoreQueryFilters()
            .Where(t => taskIds.Contains(t.Id) && !t.IsDeleted)
            .ToListAsync();

        if (!tasks.Any())
            return false;

        foreach (var task in tasks)
        {
            task.IsDeleted = true;
            task.DeletedAt = DateTime.UtcNow;
            task.DeletedBy = userId;

            await _auditService.LogDeleteAsync(userId, userName, "Task", task.Id, task.Title);
        }

        _unitOfWork.Tasks.UpdateRange(tasks);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> BulkUpdateStatusAsync(int[] taskIds, string status, string userId, string userName)
    {
        var tasks = await _context.ProjectTasks
            .Where(t => taskIds.Contains(t.Id))
            .ToListAsync();

        if (!tasks.Any())
            return false;

        foreach (var task in tasks)
        {
            var oldStatus = task.Status;
            task.Status = status;
            task.UpdatedBy = userId;

            await _auditService.LogUpdateAsync(userId, userName, "Task", task.Id, task.Title,
                new { Status = oldStatus }, new { Status = status });
        }

        _unitOfWork.Tasks.UpdateRange(tasks);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<TaskViewModel>> GetDeletedTasksAsync()
    {
        var tasks = await _context.ProjectTasks
            .IgnoreQueryFilters()
            .Include(t => t.Project)
            .Include(t => t.AssignedTo)
            .Where(t => t.IsDeleted)
            .ToListAsync();

        return tasks.Select(t => MapToViewModel(t));
    }

    public Task<int> GetTotalTasksCountAsync()
    {
        return _context.ProjectTasks.CountAsync();
    }

    public Task<int> GetMyTasksCountAsync(string userId)
    {
        return _context.ProjectTasks.CountAsync(t => t.AssignedToId == userId && t.Status != "Completed");
    }

    public async Task<Dictionary<string, int>> GetTaskStatusCountsAsync()
    {
        return await _context.ProjectTasks
            .GroupBy(t => t.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Status, x => x.Count);
    }

    private TaskViewModel MapToViewModel(ProjectTask task)
    {
        return new TaskViewModel
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            ProjectId = task.ProjectId,
            ProjectName = task.Project?.Name,
            Status = task.Status,
            Progress = task.Progress,
            Priority = task.Priority,
            DueDate = task.DueDate,
            AssignedToId = task.AssignedToId,
            AssignedToName = task.AssignedTo?.FullName,
            EstimatedHours = task.EstimatedHours,
            ActualHours = task.ActualHours,
            CreatedAt = task.CreatedAt,
            CreatedBy = task.CreatedBy
        };
    }
}
