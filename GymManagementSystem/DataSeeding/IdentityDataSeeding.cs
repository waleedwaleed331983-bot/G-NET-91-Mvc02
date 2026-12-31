using GymManagementSystem.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.DataSeeding
{
    public static class IdentityDataSeeding
    {
        public static async Task SeedIdentityDataSeeding(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager, ILogger logger)
        {
            try
            {
                var roles = await roleManager.Roles.AnyAsync();
                if (!roles)
                {
                    await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                    await roleManager.CreateAsync(new IdentityRole("Admin"));
                }
                else
                {
                    logger.LogInformation("Roles already seeded.");
                }
                var users = await userManager.Users.AnyAsync();
                if (!users)
                {
                    var superAdmin = new ApplicationUser()
                    {
                        FirstName = "Gym",
                        LastName = "Admin",
                        UserName = "GumAdmin",
                        Email = "admin@gmail.com",
                        PhoneNumber = "01236547891"
                    };
                    var admin = new ApplicationUser()
                    {
                        FirstName = "Front",
                        LastName = "Desk",
                        UserName = "FrontDesk",
                        Email = "desk@gmail.com",
                        PhoneNumber = "01154700258"
                    };
                    var result = await userManager.CreateAsync(superAdmin, "P@ssw0rd");
                    if (result.Succeeded)
                        await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");
                    result = await userManager.CreateAsync(admin, "P@ssw0rd");
                    if (result.Succeeded)
                        await userManager.AddToRoleAsync(admin, "Admin");
                    logger.LogInformation("Users and Roles seeded.");
                }
                else
                {
                    logger.LogInformation("Users have already seeded.");
                }
            }
            catch (Exception ex)
            {
                logger.LogError($"An error occured while seeding identity data: {ex.InnerException}");
                throw;
            }
        }
    }
}
