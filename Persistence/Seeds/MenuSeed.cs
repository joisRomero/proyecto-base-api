using Domain.Entities;
using Persistence.Context;

namespace Persistence.Seeds
{
    public static class MenuSeed
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            if (!context.Menus.Any())
            {
                var menus = new List<Menu>
                {
                    new() { Id = 1, Nombre = "Inicio", Icono = "pi pi-home", URL = "inicio"},
                    new() { Id = 2, Nombre = "Clientes", Icono = "pi pi-users", URL="clientes"},
                    new() { Id = 3, Nombre = "Usuarios", Icono = "pi pi-users", URL="usuarios"},
                };

                await context.Menus.AddRangeAsync(menus);
                await context.SaveChangesAsync();
            }
        }
    }
}
