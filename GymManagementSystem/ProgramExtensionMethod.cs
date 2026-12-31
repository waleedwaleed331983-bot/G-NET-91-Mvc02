using GymManagementSystem.Contexts;
using GymManagementSystem.DataSeeding;
using GymManagementSystem.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace GymManagementSystem
{
    public static class ProgramExtensionMethod
    {
        public static async Task MigrateAndSeed(this WebApplication app)
        {

            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<MyContextClass>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            var pending = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();
            if (pending.Count > 0)
            {
                logger.LogInformation($"Apply {pending.Count}"); await dbContext.Database.MigrateAsync();
            }
            var path = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "files");

            await GymDataSeeding.SeedAsync(dbContext, path, logger);
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            await IdentityDataSeeding.SeedIdentityDataSeeding(roleManager, userManager, logger);

        }
    }
}
