using Application.Features.Account.Commands.AutenticacionUsuario;
using Application.Features.Account.Commands.RefrescarToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : AbstractController
    {
        [HttpPost("autenticacion")]
        [AllowAnonymous]
        public async Task<IActionResult> Autenticacion(AutenticacionUsuarioCommand request)
        {
            var result = await Mediator.Send(request);
            return Ok(result);
        }

        [HttpPost("refrescarToken")]
        [AllowAnonymous]
        public async Task<IActionResult> RefrescarToken(RefrescarTokenCommand request)
        {
            var result = await Mediator.Send(request);
            return Ok(result);
        }
    }
}
