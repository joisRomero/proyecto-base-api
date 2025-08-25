using Application.Common.Wrappers;
using Application.DTOs.Usuario;
using Application.Interfaces;
using MediatR;

namespace Application.Features.Usuarios.Commands.CrearUsuario
{
    public class CrearUsuarioCommand : IRequest<Response<string>>
    {
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? Correo { get; set; }
        public string? NombreUsuario { get; set; }
        public string? Password { get; set; }
        public string? ConfirmPassword { get; set; }
    }

    public class CrearUsuarioCommandHandler : IRequestHandler<CrearUsuarioCommand, Response<string>>
    {
        private readonly IUsuarioService _usuarioService;
        public CrearUsuarioCommandHandler(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }
        public async Task<Response<string>> Handle(CrearUsuarioCommand request, CancellationToken cancellationToken)
        {
            return await _usuarioService.CrearUsuario(new CrearUsuarioRequest
            {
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
