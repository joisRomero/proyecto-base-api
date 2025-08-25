using Application.Common.Wrappers;
using Application.DTOs.Common;
using Application.DTOs.Usuario;

namespace Application.Interfaces
{
    public interface IUsuarioService
    {
        Task<Response<string>> CrearUsuario(CrearUsuarioRequest request);
        Task<Response<string>> EditarUsuario(EditarUsuarioRequest request);
        Task<Response<UsuarioDto>> ObtenerPorId(string id);
        Task<Response<string>> EliminarUsuario(string id);
        Task<PagedResponseDto<IEnumerable<UsuarioDto>>> ObtenerTodo(int pageSize, int pageNumber, string? busqueda);
    }
}
