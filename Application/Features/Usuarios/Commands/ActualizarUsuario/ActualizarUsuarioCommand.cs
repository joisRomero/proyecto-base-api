using Application.Common.Wrappers;
using Application.DTOs.Usuario;
using Application.Interfaces;
using MediatR;

namespace Application.Features.Usuarios.Commands.ActualizarUsuario
{
    public class ActualizarUsuarioCommand : IRequest<Response<string>>
    {
        public string? Id { get; set; }
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? Correo { get; set; }
        public string? NombreUsuario { get; set; }
        public string? Password { get; set; }
        public string? ConfirmPassword { get; set; }
    }

    public class ActualizarUsuarioCommandHandler : IRequestHandler<ActualizarUsuarioCommand, Response<string>>
    {
        private readonly IUsuarioService _usuarioService;
        public ActualizarUsuarioCommandHandler(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }
        public async Task<Response<string>> Handle(ActualizarUsuarioCommand request, CancellationToken cancellationToken)
        {
            return await _usuarioService.EditarUsuario(new EditarUsuarioRequest
            {
                Id = request.Id,
                Nombre = request.Nombre,
                Apellido = request.Apellido,
                Email = request.Correo,
                UserName = request.NombreUsuario,
                Password = request.Password,
                ConfirmPassword = request.ConfirmPassword
            });
        }
    }
}
