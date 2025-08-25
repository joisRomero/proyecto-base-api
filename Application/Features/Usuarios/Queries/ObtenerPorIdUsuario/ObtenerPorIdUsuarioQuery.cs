using Application.Common.Wrappers;
using Application.DTOs.Usuario;
using Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Usuarios.Queries.ObtenerPorIdUsuario
{
    public class ObtenerPorIdUsuarioQuery : IRequest<Response<UsuarioDto>>
    {
        public string? Id { get; set; }
    }

    public class ObtenerPorIdUsuarioQueryHandler : IRequestHandler<ObtenerPorIdUsuarioQuery, Response<UsuarioDto>>
    {
        private readonly IUsuarioService _usuarioService;
        public ObtenerPorIdUsuarioQueryHandler(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }
        public async Task<Response<UsuarioDto>> Handle(ObtenerPorIdUsuarioQuery request, CancellationToken cancellationToken)
        {
            return await _usuarioService.ObtenerPorId(request.Id);
        }
    }
}
