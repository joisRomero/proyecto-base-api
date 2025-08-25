using Application.DTOs.Account;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;

namespace Persistence.Repository
{
    public class UserRepository(ApplicationDbContext context, RoleManager<IdentityRole> roleManager) : IUserRepository
    {
        private readonly ApplicationDbContext _context = context;
        private readonly RoleManager<IdentityRole> _roleManager = roleManager;

        public async Task<ObtenerMenuResponseDto> ObtenerMenus(string rol)
        {
            var resultRol = await _roleManager.FindByNameAsync(rol);
            if (resultRol == null)
            {
                return new ObtenerMenuResponseDto();
            }
            List<Menu> rolesMenus = await _context.RolesMenus
                            .Include(rm => rm.Menu)
                            .Where(rm => rm != null && rm.IdRol != null && rm.IdRol == resultRol.Id && rm.Estado == "A" && rm.Menu != null)
                            .Select(rm => rm.Menu)
                            .ToListAsync();

            var listaUrl = rolesMenus.Where(menu => menu != null && menu.URL != null).Select(menu => menu.URL);

            var menus = rolesMenus
                            .Where(menu => menu != null && menu.IdMenuPadre == null)
                            .Select(menu => new MenuDto
                            {
                                Icono = menu.Icono,
                                Nombre = menu.Nombre,
                                URL = menu.URL,
                                SubMenus = rolesMenus
                                            .Where(a => a != null && a.IdMenuPadre == menu.Id)
                                            .Select(b => new MenuDto
                                            {
                                                Icono = b.Icono,
                                                Nombre = b.Nombre,
                                                URL = b.URL,
                                            })
                            })
                            .ToList();

            var respuesta = new ObtenerMenuResponseDto()
            {
                Menus = menus,
                ListUrl = listaUrl
            };


            return respuesta;
        }
    }
}
