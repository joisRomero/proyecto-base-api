using Application.DTOs.Cliente;
using Application.DTOs.Common;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IClienteRepository : IGenericRepository<Cliente>
    {
        Task<PagedResponseDto<IEnumerable<ClienteDto>>> ObtenerTodo(int pageSize, int pageNumber, string? busqueda);
    }
}
