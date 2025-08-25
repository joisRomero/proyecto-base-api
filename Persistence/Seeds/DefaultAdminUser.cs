using Microsoft.AspNetCore.Identity;
using Application.Common.Enums;
using Domain.Entities;

namespace Persistence.Seeds
{
    public static class DefaultAdminUser
    {
        public static async Task SeedAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManger)
        {
            //Seed default Admin User
            var defaultUser = new ApplicationUser
            {
                FirstName = "Carlos",
                LastName = "Peres Reyes",
                UserName = "admin",
                Email = "admin@mail.com",
                EmailConfirmed = true,
                PhoneNumberConfirmed = true,
                NormalizedEmail = "ADMIN@ADMIN.COM",
                NormalizedUserName = "ADMIN",
                State = "SA",
                PhoneNumber = "51926783703",
                TenantId = Guid.NewGuid().ToString(),
                DateCreate = DateTime.Now
            };

            if (userManager.Users.All(u => u.Id != defaultUser.Id))
            {
                var user = await userManager.FindByEmailAsync(defaultUser.Email);
                if (user == null) 
                {
                    await userManager.CreateAsync(defaultUser, "Admin123*");
                    await userManager.AddToRoleAsync(defaultUser, Roles.Administrador.ToString());
                }
            }
        }
    }
}
