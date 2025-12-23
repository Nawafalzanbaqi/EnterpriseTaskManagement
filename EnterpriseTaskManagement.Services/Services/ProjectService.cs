using EnterpriseTaskManagement.Data;
using EnterpriseTaskManagement.Data.Interfaces;
using EnterpriseTaskManagement.Data.Models;
using EnterpriseTaskManagement.Services.Interfaces;
using EnterpriseTaskManagement.Services.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseTaskManagement.Services.Services;

public class ProjectService : IProjectService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;
    private readonly ApplicationDbContext _context;

    public ProjectService(IUnitOfWork unitOfWork, IAuditService auditService, ApplicationDbContext context)
    {
        _unitOfWork = unitOfWork;
        _auditService = auditService;
        _context = context;
    }

    public async Task<IEnumerable<ProjectViewModel>> GetAllProjectsAsync(bool includeDeleted = false)
    {
        var query = _context.Projects
            .Include(p => p.Manager)
            .Include(p => p.Tasks)
            .AsQueryable();

        if (includeDeleted)
        {
            query = query.IgnoreQueryFilters();
        }

        var projects = await query.ToListAsync();

        return projects.Select(p => MapToViewModel(p));
    }

    public async Task<ProjectViewModel?> GetProjectByIdAsync(int id, bool includeDeleted = false)
    {
        var query = _context.Projects
            .Include(p => p.Manager)
            .Include(p => p.Tasks)
            .AsQueryable();

        if (includeDeleted)
        {
            query = query.IgnoreQueryFilters();
        }

        var project = await query.FirstOrDefaultAsync(p => p.Id == id);

        return project != null ? MapToViewModel(project) : null;
    }

    public async Task<ProjectViewModel> CreateProjectAsync(CreateProjectViewModel model, string userId, string userName)
    {
        var project = new Project
        {
            Name = model.Name,
            Description = model.Description,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            Status = model.Status,
            Priority = model.Priority,
            ManagerId = model.ManagerId,
            CreatedBy = userId
        };

        await _unitOfWork.Projects.AddAsync(project);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogCreateAsync(userId, userName, "Project", project.Id, project.Name, model);

        return (await GetProjectByIdAsync(project.Id))!;
    }

    public async Task<bool> UpdateProjectAsync(UpdateProjectViewModel model, string userId, string userName)
    {
        var project = await _context.Projects
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.Id == model.Id);

        if (project == null || project.IsDeleted)
            return false;

        var oldValues = new
        {
            project.Name,
            project.Description,
            project.StartDate,
            project.EndDate,
            project.Status,
            project.Progress,
            project.Priority,
            project.ManagerId
        };

        project.Name = model.Name;
        project.Description = model.Description;
        project.StartDate = model.StartDate;
        project.EndDate = model.EndDate;
        project.Status = model.Status;
        project.Progress = model.Progress;
        project.Priority = model.Priority;
        project.ManagerId = model.ManagerId;
        project.UpdatedBy = userId;

        _unitOfWork.Projects.Update(project);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogUpdateAsync(userId, userName, "Project", project.Id, project.Name, oldValues, model);

        return true;
    }

    public async Task<bool> DeleteProjectAsync(int id, string userId, string userName)
    {
        var project = await _context.Projects
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (project == null || project.IsDeleted)
            return false;

        project.IsDeleted = true;
        project.DeletedAt = DateTime.UtcNow;
        project.DeletedBy = userId;

        _unitOfWork.Projects.Update(project);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogDeleteAsync(userId, userName, "Project", project.Id, project.Name);

        return true;
    }

    public async Task<bool> RestoreProjectAsync(int id, string userId, string userName)
    {
        var project = await _context.Projects
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (project == null || !project.IsDeleted)
            return false;

        project.IsDeleted = false;
        project.DeletedAt = null;
        project.DeletedBy = null;

        _unitOfWork.Projects.Update(project);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogRestoreAsync(userId, userName, "Project", project.Id, project.Name);

        return true;
    }

    public async Task<IEnumerable<ProjectViewModel>> GetDeletedProjectsAsync()
    {
        var projects = await _context.Projects
            .IgnoreQueryFilters()
            .Include(p => p.Manager)
            .Include(p => p.Tasks)
            .Where(p => p.IsDeleted)
            .ToListAsync();

        return projects.Select(p => MapToViewModel(p));
    }

    public async Task<IEnumerable<ProjectViewModel>> GetProjectsByManagerAsync(string managerId)
    {
        var projects = await _context.Projects
            .Include(p => p.Manager)
            .Include(p => p.Tasks)
            .Where(p => p.ManagerId == managerId)
            .ToListAsync();

        return projects.Select(p => MapToViewModel(p));
    }

    public Task<int> GetTotalProjectsCountAsync()
    {
        return _context.Projects.CountAsync();
    }

    public Task<int> GetActiveProjectsCountAsync()
    {
        return _context.Projects.CountAsync(p => p.Status == "Active");
    }

    private ProjectViewModel MapToViewModel(Project project)
    {
        return new ProjectViewModel
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            StartDate = project.StartDate,
            EndDate = project.EndDate,
            Status = project.Status,
            Progress = project.Progress,
            Priority = project.Priority,
            ManagerId = project.ManagerId,
            ManagerName = project.Manager?.FullName,
            TaskCount = project.Tasks.Count,
            CompletedTaskCount = project.Tasks.Count(t => t.Status == "Completed"),
            CreatedAt = project.CreatedAt,
            CreatedBy = project.CreatedBy
        };
    }
}
