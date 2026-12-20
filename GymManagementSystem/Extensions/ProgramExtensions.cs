using GymManagementSystem.Contexts;
using GymManagementSystem.DataSeeding;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Entities.Identity;

namespace GymManagementSystem.Extensions
{
    public static class ProgramExtensions
    {
        public async static Task MigrateSeedingAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            var pending = (await dbContext.Database.GetPendingMigrationsAsync());

            if (pending.Count() > 0)
            {
                logger.LogInformation($"Apply Pendib=ng Migrations with Count:{pending.Count()}");
                await dbContext.Database.MigrateAsync();
            }
            //C: \Users\Mariam\Downloads\files
            var folderSeedPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "files");
            await GymDataSeeding.SeedAsync(dbContext, folderSeedPath, logger);

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            await IdentityDataSeeding.SeedIdentityAsync(userManager, roleManager, logger);

        }
    }
}
