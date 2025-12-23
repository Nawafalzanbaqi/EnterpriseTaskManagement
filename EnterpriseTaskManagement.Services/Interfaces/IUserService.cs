using EnterpriseTaskManagement.Services.ViewModels;

namespace EnterpriseTaskManagement.Services.Interfaces;

public interface IUserService
{
    Task<IEnumerable<UserViewModel>> GetAllUsersAsync();
    Task<UserViewModel?> GetUserByIdAsync(string id);
    Task<UserViewModel?> GetUserByEmailAsync(string email);
    Task<bool> CreateUserAsync(CreateUserViewModel model);
    Task<bool> UpdateUserAsync(UpdateUserViewModel model);
    Task<bool> DeleteUserAsync(string id);
    Task<bool> ChangeUserRoleAsync(string userId, string role);
    Task<IEnumerable<UserViewModel>> GetUsersByRoleAsync(string role);
    Task<Dictionary<string, int>> GetUserStatisticsAsync();
}
