using BazarPlatform.Core.Entities;
using BazarPlatform.Core.Entities.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace BazarPlatform.Infrastructure.Data.Seeders;

public static class AdminSeeder
{
    public static async Task SeedAdminAccountAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole<Guid>> roleManager, IConfiguration configuration)
    {
        var roles = new[] { AspRoles.Admin, AspRoles.Member, AspRoles.Librarian };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>(role));
            }
        }

        var adminEmail = configuration["DefaultAdmin:Email"];
        var adminPassword = configuration["DefaultAdmin:Password"];

        if (adminEmail == null || adminPassword == null)
        {
            return;
        }
        
        var admin = await userManager.FindByEmailAsync(adminEmail);

        if (admin == null)
        {
            var newAdmin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FirstName = "Super",
                LastName = "Admin",
                EmailConfirmed = true,
                IsVerified = true,
            };
            
            var result = await userManager.CreateAsync(newAdmin, adminPassword);

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(newAdmin, AspRoles.Admin);
            }
        }
    }
}