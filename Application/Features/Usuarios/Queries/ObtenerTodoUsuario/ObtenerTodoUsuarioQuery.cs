using Application.Common.Wrappers;
using Application.DTOs.Usuario;
using Application.Interfaces;
using MediatR;

namespace Application.Features.Usuarios.Queries.ObtenerTodoUsuario
{
    public class ObtenerTodoUsuarioQuery : IRequest<PagedResponse<IEnumerable<UsuarioDto>>>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string? Busqueda { get; set; }
    }
    
    public class ObtenerTodoUsuarioQueryHandler : IRequestHandler<ObtenerTodoUsuarioQuery, PagedResponse<IEnumerable<UsuarioDto>>>
    {
        private readonly IUsuarioService _usuarioService;
        public ObtenerTodoUsuarioQueryHandler(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }
        public async Task<PagedResponse<IEnumerable<UsuarioDto>>> Handle(ObtenerTodoUsuarioQuery request, CancellationToken cancellationToken)
        {
            var result = await _usuarioService.ObtenerTodo(request.PageSize, request.PageNumber, request.Busqueda);

            return new PagedResponse<IEnumerable<UsuarioDto>>(result.Data, request.PageNumber, request.PageSize, result.TotalRecord);
        }
    }
}
