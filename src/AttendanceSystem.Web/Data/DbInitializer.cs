using AttendanceSystem.Web.Models.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Web.Data;

public static class DbInitializer
{
    private const string SeedAdminEmail = "admin@attendance.local";
    private const string SeedAdminPassword = "Admin@12345";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { AppRoles.Admin, AppRoles.Employee })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        if (await userManager.FindByEmailAsync(SeedAdminEmail) is null)
        {
            var admin = new ApplicationUser
            {
                UserName = SeedAdminEmail,
                Email = SeedAdminEmail,
                FullName = "系統管理員",
                EmailConfirmed = true,
                IsActive = true,
            };
            var result = await userManager.CreateAsync(admin, SeedAdminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, AppRoles.Admin);
            }
        }
    }
}
