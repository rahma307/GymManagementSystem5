using GymManagementSystem.Contexts;
using GymManagementSystem.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace GymManagementSystem.DataSeeding
{
    public static class IdentityDataSeeding
    {
        public static async Task SeedIdentityAsync(UserManager<ApplicationUser> userManger, RoleManager<IdentityRole> roleManager, ILogger logger)
        {
            if (!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            }
            if (!userManger.Users.Any())
            {
                var superAdmin = new ApplicationUser()
                {
                    FirstName = "Khaled",
                    LastName = "Ahmed",
                    Email = "mariamabdelmeged22321@gmail.com",
                    UserName = "Khaled_Ahmed",
                    PhoneNumber = "01123248755"

                };
                var Admin01 = new ApplicationUser()
                {
                    FirstName = "Mariam",
                    LastName = "Ahmed",
                    Email = "MariamAhmed12@gmail.com",
                    UserName = "Mariam_Ahmed",
                    PhoneNumber = "01534254355"

                }; var Admin02 = new ApplicationUser()
                {
                    FirstName = "Hassan",
                    LastName = "Ahmed",
                    Email = "HssanAhmed12@gmail.com",
                    UserName = "Hassan_Ahmed",
                    PhoneNumber = "01043248755"

                };
                var result = await userManger.CreateAsync(superAdmin, "P@ssw0rd");
                if (result.Succeeded)
                    await userManger.AddToRoleAsync(superAdmin, "SuperAdmin");

                var result01 = await userManger.CreateAsync(Admin01, "P@ssw0rd");
                if (result01.Succeeded)
                    await userManger.AddToRoleAsync(Admin01, "Admin");

                var result02 = await userManger.CreateAsync(Admin02, "P@ssw0rd");
                if (result02.Succeeded)
                    await userManger.AddToRoleAsync(Admin02, "Admin");

                logger.LogInformation($"Users and Roles Success to Seeded");
            }
        }
    }
}
