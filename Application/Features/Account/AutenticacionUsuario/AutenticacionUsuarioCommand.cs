using Application.Common.Exceptions;
using Application.Common.Wrappers;
using Application.DTOs.Account;
using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Account.Commands.AutenticacionUsuario
{
    public class AutenticacionUsuarioCommand : IRequest<Response<AutenticacionDto>>
    {
        public string? Email { get; set; }
        public string? Password { get; set; }
    }

    public class AutenticacionUsuarioCommandHandler : IRequestHandler<AutenticacionUsuarioCommand, Response<AutenticacionDto>>
    {
        private readonly IAccountService _accountService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserRepository _userRepository;

        public AutenticacionUsuarioCommandHandler(IAccountService accountService, UserManager<ApplicationUser> userManager, IUserRepository userRepository)
        {
            _accountService = accountService;
            _userManager = userManager;
            _userRepository = userRepository;
        }

        public async Task<Response<AutenticacionDto>> Handle(AutenticacionUsuarioCommand request, CancellationToken cancellationToken)
        {
            var usuario = await _userManager.FindByEmailAsync(request.Email) ?? throw new ApiException($"Correo electrónico o contraseña incorrectos. Por favor, inténtalo de nuevo.");

            var esClaveCorrecta = await _userManager.CheckPasswordAsync(usuario, request.Password);
            if (!esClaveCorrecta)
            {
                throw new ApiException($"Correo electrónico o contraseña incorrectos. Por favor, inténtalo de nuevo.");
            }

            var rolesList = await _userManager.GetRolesAsync(usuario);
            var rolActual = rolesList.FirstOrDefault() ?? throw new ApiException($"Correo electrónico o contraseña incorrectos. Por favor, inténtalo de nuevo.");
            var menu = await _userRepository.ObtenerMenus(rolActual);

            var tokens = await _accountService.ObtenerTokenAutenticacion(usuario, menu.ListUrl);

            var respuesta = new AutenticacionDto()
            {
                Token = tokens.Token,
                RefreshToken = tokens.RefreshToken,
                Email = usuario.Email,
                UserName = usuario.UserName,
                Rol = rolActual,
                IsVerified = usuario.EmailConfirmed,
                Menus = menu.Menus,
                Nombre = $"{usuario.FirstName} {usuario.LastName}"
            };

            return new Response<AutenticacionDto>(respuesta, $"Usuario {usuario.UserName} autenticado."); ;
        }
    }
}
