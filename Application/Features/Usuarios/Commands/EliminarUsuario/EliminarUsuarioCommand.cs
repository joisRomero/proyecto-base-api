using Application.Common.Wrappers;
using Application.Interfaces;
using MediatR;

namespace Application.Features.Usuarios.Commands.EliminarUsuario
{
    public class EliminarUsuarioCommand : IRequest<Response<string>>
    {
        public string? Id { get; set; }
    }

    public class EliminarUsuarioCommandHandler : IRequestHandler<EliminarUsuarioCommand, Response<string>>
    {
        private readonly IUsuarioService _usuarioService;
        public EliminarUsuarioCommandHandler(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }
        public async Task<Response<string>> Handle(EliminarUsuarioCommand request, CancellationToken cancellationToken)
        {
            return await _usuarioService.EliminarUsuario(request.Id);
        }
    }
}
