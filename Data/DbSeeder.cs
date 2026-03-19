using Microsoft.EntityFrameworkCore;
using EcoForumAPI.Models;
using EcoForumAPI.Services;

namespace EcoForumAPI.Data;

public static class DbSeeder
{
    public static async Task SeedRolesAsync(ForumDbContext context)
    {
        // Check if roles already exist
        if (await context.Roles.AnyAsync())
            return;

        var roles = new List<Role>
        {
            new Role { Name = "Admin" },
            new Role { Name = "User" },
            new Role { Name = "Moderator" }
        };

        await context.Roles.AddRangeAsync(roles);
        await context.SaveChangesAsync();
    }

    public static async Task SeedAdminUserAsync(ForumDbContext context)
    {
        // Check if admin user already exists
        if (await context.Users.AnyAsync(u => u.Username == "admin"))
            return;

        var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == "Admin");
        if (adminRole == null)
            return;

        var adminUser = new User
        {
            Username = "admin",
            Email = "admin@ecoforum.com",
            PasswordHash = PasswordService.HashPassword("Admin123!"),
            RoleId = adminRole.Id
        };

        await context.Users.AddAsync(adminUser);
        await context.SaveChangesAsync();
    }
}
