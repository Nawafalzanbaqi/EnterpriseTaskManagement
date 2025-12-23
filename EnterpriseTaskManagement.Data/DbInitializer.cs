using EnterpriseTaskManagement.Data.Constants;
using EnterpriseTaskManagement.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseTaskManagement.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        // Ensure database is created
        await context.Database.MigrateAsync();

        // Seed Roles
        await SeedRolesAsync(roleManager);

        // Seed Users
        var (admin, manager, user) = await SeedUsersAsync(userManager);

        // Seed Projects and Tasks
        if (!await context.Projects.AnyAsync())
        {
            await SeedProjectsAndTasksAsync(context, admin.Id, manager.Id, user.Id);
        }
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var roleName in RoleConstants.AllRoles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }
    }

    private static async Task<(ApplicationUser admin, ApplicationUser manager, ApplicationUser user)> SeedUsersAsync(
        UserManager<ApplicationUser> userManager)
    {
        // Create Admin User
        var admin = await userManager.FindByEmailAsync("admin@enterprise.com");
        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = "admin@enterprise.com",
                Email = "admin@enterprise.com",
                FirstName = "System",
                LastName = "Administrator",
                EmailConfirmed = true,
                IsActive = true
            };
            await userManager.CreateAsync(admin, "Admin@123");
            await userManager.AddToRoleAsync(admin, RoleConstants.Admin);
        }

        // Create Manager User
        var manager = await userManager.FindByEmailAsync("manager@enterprise.com");
        if (manager == null)
        {
            manager = new ApplicationUser
            {
                UserName = "manager@enterprise.com",
                Email = "manager@enterprise.com",
                FirstName = "John",
                LastName = "Manager",
                EmailConfirmed = true,
                IsActive = true
            };
            await userManager.CreateAsync(manager, "Manager@123");
            await userManager.AddToRoleAsync(manager, RoleConstants.Manager);
        }

        // Create Regular User
        var user = await userManager.FindByEmailAsync("user@enterprise.com");
        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = "user@enterprise.com",
                Email = "user@enterprise.com",
                FirstName = "Jane",
                LastName = "Developer",
                EmailConfirmed = true,
                IsActive = true
            };
            await userManager.CreateAsync(user, "User@123");
            await userManager.AddToRoleAsync(user, RoleConstants.User);
        }

        return (admin, manager, user);
    }

    private static async Task SeedProjectsAndTasksAsync(
        ApplicationDbContext context,
        string adminId,
        string managerId,
        string userId)
    {
        var random = new Random();
        var projects = new List<Project>();

        var projectNames = new[]
        {
            "Enterprise Resource Planning System",
            "Customer Relationship Management Platform",
            "Mobile Banking Application",
            "E-Commerce Marketplace",
            "Healthcare Management System",
            "Supply Chain Optimization",
            "Business Intelligence Dashboard",
            "Cloud Migration Project",
            "Cybersecurity Enhancement",
            "AI-Powered Analytics Engine"
        };

        var statuses = new[] { "Active", "Active", "Active", "Completed", "OnHold" };
        var priorities = new[] { "Low", "Medium", "High", "Critical" };
        var taskStatuses = new[] { "New", "InProgress", "Testing", "Completed", "Blocked" };

        for (int i = 0; i < 10; i++)
        {
            var startDate = DateTime.Today.AddDays(-random.Next(30, 180));
            var project = new Project
            {
                Name = projectNames[i],
                Description = $"Comprehensive {projectNames[i].ToLower()} to streamline business operations and enhance productivity.",
                StartDate = startDate,
                EndDate = startDate.AddDays(random.Next(60, 365)),
                Status = statuses[random.Next(statuses.Length)],
                Progress = random.Next(0, 101),
                Priority = priorities[random.Next(priorities.Length)],
                ManagerId = i % 2 == 0 ? managerId : adminId,
                CreatedBy = adminId,
                CreatedAt = DateTime.UtcNow.AddDays(-random.Next(1, 30))
            };

            projects.Add(project);
        }

        await context.Projects.AddRangeAsync(projects);
        await context.SaveChangesAsync();

        // Seed Tasks
        var tasks = new List<ProjectTask>();
        var taskTitles = new[]
        {
            "Design database schema",
            "Implement user authentication",
            "Create REST API endpoints",
            "Build responsive UI",
            "Write unit tests",
            "Perform security audit",
            "Deploy to staging environment",
            "Conduct user acceptance testing",
            "Optimize database queries",
            "Implement caching strategy",
            "Create documentation",
            "Setup CI/CD pipeline"
        };

        foreach (var project in projects)
        {
            int taskCount = random.Next(5, 8);
            for (int j = 0; j < taskCount; j++)
            {
                var task = new ProjectTask
                {
                    Title = $"{taskTitles[random.Next(taskTitles.Length)]} - {project.Name}",
                    Description = $"Detailed implementation of {taskTitles[j % taskTitles.Length].ToLower()} for the project.",
                    ProjectId = project.Id,
                    Status = taskStatuses[random.Next(taskStatuses.Length)],
                    Progress = random.Next(0, 101),
                    Priority = priorities[random.Next(priorities.Length)],
                    DueDate = DateTime.Today.AddDays(random.Next(-10, 60)),
                    AssignedToId = j % 2 == 0 ? userId : managerId,
                    EstimatedHours = random.Next(4, 40),
                    ActualHours = random.Next(2, 35),
                    CreatedBy = managerId,
                    CreatedAt = DateTime.UtcNow.AddDays(-random.Next(1, 20))
                };

                tasks.Add(task);
            }
        }

        await context.ProjectTasks.AddRangeAsync(tasks);
        await context.SaveChangesAsync();
    }
}
