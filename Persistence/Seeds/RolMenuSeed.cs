using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Seeds
{
    public class RolMenuSeed
    {
        public static async Task SeedAsync(ApplicationDbContext context, RoleManager<IdentityRole> roleManager)
        {
            if (context.RolesMenus.Any()) return;

            var menus = await context.Menus.AsNoTracking().ToListAsync();

            var adminRole = await roleManager.FindByNameAsync("Admin");
            var basicRole = await roleManager.FindByNameAsync("Basic");

            if (adminRole == null || basicRole == null)
                throw new Exception("Roles no encontrados al crear RolMenu.");


            var rolMenus = new List<RolMenu>()
            {                
                new(){ Id = 1, IdRol = adminRole.Id, IdMenu = 1},
                new(){ Id = 2, IdRol = adminRole.Id, IdMenu = 3},


                new(){ Id = 3, IdRol = basicRole.Id, IdMenu = 1},
                new(){ Id = 4, IdRol = basicRole.Id, IdMenu = 2},
            };
            
            await context.RolesMenus.AddRangeAsync(rolMenus);
            await context.SaveChangesAsync();
        }
    }
}
