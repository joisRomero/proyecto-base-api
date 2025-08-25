using Application.Common.Exceptions;
using Application.Common.Utils;
using Application.Common.Wrappers;
using Application.Interfaces;
using MediatR;

namespace Application.Features.Clientes.Commands.EliminarClienteCommand
{
    public class EliminarClienteCommand : IRequest<Response<int>>
    {
        public int Id { get; set; }
    }

    public class EliminarClienteCommandHanlder : IRequestHandler<EliminarClienteCommand, Response<int>>
    {

        private readonly IUnitOfWork _unitOfWork;
        public EliminarClienteCommandHanlder(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

        }
        public async Task<Response<int>> Handle(EliminarClienteCommand request, CancellationToken cancellationToken)
        {
            var cliente = await _unitOfWork.Cliente.GetByIdAsync(request.Id)
                ?? throw new ApiException($"Registro no encontrado con el id {request.Id}");

            cliente.Estado = Constantes.EstadoInactivo;
            await _unitOfWork.Cliente.UpdateAsync(cliente);
            await _unitOfWork.SaveAsync();
            return new Response<int>(cliente.Id, Constantes.MensajeEliminacion);
        }
    }
}
