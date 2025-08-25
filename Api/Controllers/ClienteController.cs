using Application.Features.Clientes.Commands.ActualizarClienteCommand;
using Application.Features.Clientes.Commands.CrearClienteCommand;
using Application.Features.Clientes.Commands.EliminarClienteCommand;
using Application.Features.Clientes.Queries.ObtenerPorIdCliente;
using Application.Features.Clientes.Queries.ObtenerTodoCliente;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.V1
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : AbstractController
    {
        [HttpPost("Crear")]
        public async Task<IActionResult> Crear(CrearClienteCommand command)
        {
            var result = await Mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("Actualizar")]
        public async Task<IActionResult> Actualizar(ActualizarClienteCommand command)
        {
            var result = await Mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("Eliminar")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var result = await Mediator.Send(new EliminarClienteCommand() { Id = id });
            return Ok(result);
        }

        [HttpGet("ObtenerPorId")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var result = await Mediator.Send(new ObtenerPorIdClienteQuery() { Id = id });
            return Ok(result);
        }

        [HttpGet("ObtenerTodo")]
        public async Task<IActionResult> ObtenerTodo([FromQuery]ObtenerTodoClienteQuery query)
        {
            var result = await Mediator.Send(query);
            return Ok(result);
        }
    }
}
