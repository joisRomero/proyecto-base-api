using Application.Common.Utils;
using Application.DTOs.Cliente;
using Application.DTOs.Common;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;

namespace Persistence.Repository
{
    public class ClienteRepository : GenericRepository<Cliente>, IClienteRepository
    {
        private readonly ApplicationDbContext _context;
        public ClienteRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<PagedResponseDto<IEnumerable<ClienteDto>>> ObtenerTodo(int pageSize, int pageNumber, string? busqueda)
        {
            var query = _context.Clientes.Where(u => !string.IsNullOrEmpty(u.Estado) && u.Estado.Equals(Constantes.EstadoActivo)).AsQueryable();
            if (!string.IsNullOrEmpty(busqueda))
            {
                query = query.Where(u => (!string.IsNullOrEmpty(u.Nombres) && u.Nombres.Contains(busqueda))
                                        || (!string.IsNullOrEmpty(u.Telefono) && u.Telefono.Contains(busqueda))
                                        || (!string.IsNullOrEmpty(u.Email) && u.Email.Contains(busqueda))
                );
            }

            var totalRecord = await query.CountAsync();

            var data = await query
                .OrderByDescending(u => u.FechaCreacion)
                .Select(c => new ClienteDto
                {
                    Id = c.Id,
                    Nombres = c.Nombres,
                    Telefono = c.Telefono,
                    Email = c.Email,
                    Estado = c.Estado,
                })
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var response = new PagedResponseDto<IEnumerable<ClienteDto>>(data, totalRecord);
            return response;
        }
    }
}
