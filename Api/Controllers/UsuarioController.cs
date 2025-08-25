using Application.Features.Usuarios.Commands.ActualizarUsuario;
using Application.Features.Usuarios.Commands.CrearUsuario;
using Application.Features.Usuarios.Commands.EliminarUsuario;
using Application.Features.Usuarios.Queries.ObtenerPorIdUsuario;
using Application.Features.Usuarios.Queries.ObtenerTodoUsuario;
using Microsoft.AspNetCore.Mvc;


namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : AbstractController
    {
        [HttpPost("Crear")]
        public async Task<IActionResult> Crear(CrearUsuarioCommand command)
        {
            var result = await Mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("Actualizar")]
        public async Task<IActionResult> Actualizar(ActualizarUsuarioCommand command)
        {
            var result = await Mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("Eliminar")]
        public async Task<IActionResult> Eliminar(string id)
        {
            var result = await Mediator.Send(new EliminarUsuarioCommand() { Id = id });
            return Ok(result);
        }

        [HttpGet("ObtenerPorId")]
        public async Task<IActionResult> ObtenerPorId(string id)
        {
            var result = await Mediator.Send(new ObtenerPorIdUsuarioQuery() { Id = id });
            return Ok(result);
        }

        [HttpGet("ObtenerTodo")]
        public async Task<IActionResult> ObtenerTodo([FromQuery] ObtenerTodoUsuarioQuery query)
        {
            var result = await Mediator.Send(query);
            return Ok(result);
        }
    }
}
