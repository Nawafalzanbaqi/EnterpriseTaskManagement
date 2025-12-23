using EnterpriseTaskManagement.Services.ViewModels;

namespace EnterpriseTaskManagement.Services.Interfaces;

public interface ITaskService
{
    Task<IEnumerable<TaskViewModel>> GetAllTasksAsync(bool includeDeleted = false);
    Task<TaskViewModel?> GetTaskByIdAsync(int id, bool includeDeleted = false);
    Task<IEnumerable<TaskViewModel>> GetTasksByProjectAsync(int projectId);
    Task<IEnumerable<TaskViewModel>> GetTasksByUserAsync(string userId);
    Task<TaskViewModel> CreateTaskAsync(CreateTaskViewModel model, string userId, string userName);
    Task<bool> UpdateTaskAsync(UpdateTaskViewModel model, string userId, string userName);
    Task<bool> UpdateTaskStatusAsync(UpdateTaskStatusViewModel model, string userId, string userName);
    Task<bool> DeleteTaskAsync(int id, string userId, string userName);
    Task<bool> RestoreTaskAsync(int id, string userId, string userName);
    Task<bool> BulkDeleteTasksAsync(int[] taskIds, string userId, string userName);
    Task<bool> BulkUpdateStatusAsync(int[] taskIds, string status, string userId, string userName);
    Task<IEnumerable<TaskViewModel>> GetDeletedTasksAsync();
    Task<int> GetTotalTasksCountAsync();
    Task<int> GetMyTasksCountAsync(string userId);
    Task<Dictionary<string, int>> GetTaskStatusCountsAsync();
}
