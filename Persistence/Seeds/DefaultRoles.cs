using Microsoft.AspNetCore.Identity;
using Application.Common.Enums;
using Domain.Entities;

namespace Persistence.Seeds
{
    public static class DefaultRoles
    {
        public static async Task SeedAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManger)
        {
            await roleManger.CreateAsync(new IdentityRole(Roles.Administrador.ToString()));
            await roleManger.CreateAsync(new IdentityRole(Roles.Basic.ToString()));
        }
    }
}
