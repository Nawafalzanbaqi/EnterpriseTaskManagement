using EnterpriseTaskManagement.Data.Models;
using EnterpriseTaskManagement.Services.Interfaces;
using EnterpriseTaskManagement.Services.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseTaskManagement.Services.Services;

public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UserService(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<IEnumerable<UserViewModel>> GetAllUsersAsync()
    {
        var users = await _userManager.Users.ToListAsync();
        var userViewModels = new List<UserViewModel>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            userViewModels.Add(MapToViewModel(user, roles.ToList()));
        }

        return userViewModels;
    }

    public async Task<UserViewModel?> GetUserByIdAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
            return null;

        var roles = await _userManager.GetRolesAsync(user);
        return MapToViewModel(user, roles.ToList());
    }

    public async Task<UserViewModel?> GetUserByEmailAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            return null;

        var roles = await _userManager.GetRolesAsync(user);
        return MapToViewModel(user, roles.ToList());
    }

    public async Task<bool> CreateUserAsync(CreateUserViewModel model)
    {
        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FirstName = model.FirstName,
            LastName = model.LastName,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, model.Role);
            return true;
        }

        return false;
    }

    public async Task<bool> UpdateUserAsync(UpdateUserViewModel model)
    {
        var user = await _userManager.FindByIdAsync(model.Id);
        if (user == null)
            return false;

        user.Email = model.Email;
        user.UserName = model.Email;
        user.FirstName = model.FirstName;
        user.LastName = model.LastName;
        user.IsActive = model.IsActive;

        var result = await _userManager.UpdateAsync(user);
        return result.Succeeded;
    }

    public async Task<bool> DeleteUserAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
            return false;

        var result = await _userManager.DeleteAsync(user);
        return result.Succeeded;
    }

    public async Task<bool> ChangeUserRoleAsync(string userId, string role)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return false;

        var currentRoles = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, currentRoles);
        
        var result = await _userManager.AddToRoleAsync(user, role);
        return result.Succeeded;
    }

    public async Task<IEnumerable<UserViewModel>> GetUsersByRoleAsync(string role)
    {
        var users = await _userManager.GetUsersInRoleAsync(role);
        var userViewModels = new List<UserViewModel>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            userViewModels.Add(MapToViewModel(user, roles.ToList()));
        }

        return userViewModels;
    }

    public async Task<Dictionary<string, int>> GetUserStatisticsAsync()
    {
        var total = await _userManager.Users.CountAsync();
        var active = await _userManager.Users.CountAsync(u => u.IsActive);
        var admins = (await _userManager.GetUsersInRoleAsync("Admin")).Count;
        var managers = (await _userManager.GetUsersInRoleAsync("Manager")).Count;
        var regularUsers = (await _userManager.GetUsersInRoleAsync("User")).Count;

        return new Dictionary<string, int>
        {
            { "Total", total },
            { "Active", active },
            { "Admins", admins },
            { "Managers", managers },
            { "Users", regularUsers }
        };
    }

    private UserViewModel MapToViewModel(ApplicationUser user, List<string> roles)
    {
        return new UserViewModel
        {
            Id = user.Id,
            Email = user.Email!,
            FirstName = user.FirstName,
            LastName = user.LastName,
            FullName = user.FullName,
            IsActive = user.IsActive,
            Role = roles.FirstOrDefault() ?? "User", // Assuming single role for simplicity in UI
            Roles = roles,
            CreatedAt = user.CreatedAt,
            LastLoginAt = user.LastLoginAt
        };
    }
}
