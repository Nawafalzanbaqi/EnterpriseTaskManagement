using EnterpriseTaskManagement.Services.ViewModels;

namespace EnterpriseTaskManagement.Services.Interfaces;

public interface IProjectService
{
    Task<IEnumerable<ProjectViewModel>> GetAllProjectsAsync(bool includeDeleted = false);
    Task<ProjectViewModel?> GetProjectByIdAsync(int id, bool includeDeleted = false);
    Task<ProjectViewModel> CreateProjectAsync(CreateProjectViewModel model, string userId, string userName);
    Task<bool> UpdateProjectAsync(UpdateProjectViewModel model, string userId, string userName);
    Task<bool> DeleteProjectAsync(int id, string userId, string userName);
    Task<bool> RestoreProjectAsync(int id, string userId, string userName);
    Task<IEnumerable<ProjectViewModel>> GetDeletedProjectsAsync();
    Task<IEnumerable<ProjectViewModel>> GetProjectsByManagerAsync(string managerId);
    Task<int> GetTotalProjectsCountAsync();
    Task<int> GetActiveProjectsCountAsync();
}
