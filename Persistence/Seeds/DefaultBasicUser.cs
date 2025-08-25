using Microsoft.AspNetCore.Identity;
using Application.Common.Enums;
using Domain.Entities;
using Application.Common.Utils;

namespace Persistence.Seeds
{
    public static class DefaultBasicUser
    {
        public static async Task SeedAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManger)
        {
            //Seed default Admin User
            var defaultUser = new ApplicationUser
            {
                FirstName = "Juan",
                LastName = "Rivas Peres",
                UserName = "basic",
                Email = "basic@mail.com",
                EmailConfirmed = true,
                PhoneNumberConfirmed = true,
                NormalizedEmail = "BASIC@BASIC.COM",
                NormalizedUserName = "BASIC",
                State = Constantes.EstadoActivo,
                TenantId = Guid.NewGuid().ToString(),
                DateCreate = DateTime.Now
            };

            if (userManager.Users.All(u => u.Id != defaultUser.Id))
            {
                var user = await userManager.FindByEmailAsync(defaultUser.Email);
                if (user == null)
                {
                    await userManager.CreateAsync(defaultUser, "Basic123*");
                    await userManager.AddToRoleAsync(defaultUser, Roles.Basic.ToString());
                }
            }
        }
    }
}
