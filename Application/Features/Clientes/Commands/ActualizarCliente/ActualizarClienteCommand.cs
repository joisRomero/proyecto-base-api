using Application.Common.Exceptions;
using Application.Common.Wrappers;
using Application.Interfaces;
using MediatR;

namespace Application.Features.Clientes.Commands.ActualizarClienteCommand
{
    public class ActualizarClienteCommand : IRequest<Response<int>>
    {
        public int Id { get; set; }
        public string? Nombres { get; set; }
        public string? Telefono { get; set; }
        public string? Email { get; set; }
    }

    public class ActualizarClienteCommandHandler : IRequestHandler<ActualizarClienteCommand, Response<int>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public ActualizarClienteCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Response<int>> Handle(ActualizarClienteCommand request, CancellationToken cancellationToken)
        {
            var cliente = await _unitOfWork.Cliente.GetByIdAsync(request.Id) 
                ?? throw new ApiException($"Registro no encontrado con el id {request.Id}");

            cliente.Nombres = request.Nombres;
            cliente.Telefono = request.Telefono;
            cliente.Email = request.Email;

            await _unitOfWork.Cliente.UpdateAsync(cliente);
            await _unitOfWork.SaveAsync();

            return new Response<int>(cliente.Id);
        }
    }
}
