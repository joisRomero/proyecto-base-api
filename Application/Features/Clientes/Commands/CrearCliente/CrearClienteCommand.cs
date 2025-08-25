using AutoMapper;
using MediatR;
using Application.Common.Wrappers;
using Application.Interfaces;
using Domain.Entities;
using Application.Common.Utils;

namespace Application.Features.Clientes.Commands.CrearClienteCommand
{
    public class CrearClienteCommand : IRequest<Response<int>>
    {
        public string? Nombres { get; set; }
        public string? Telefono { get; set; }
        public string? Email { get; set; }
    }
    public class CrearClienteCommandHandler : IRequestHandler<CrearClienteCommand, Response<int>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public CrearClienteCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Response<int>> Handle(CrearClienteCommand request, CancellationToken cancellationToken)
        {
            var nuevoRegistro = _mapper.Map<Cliente>(request);
            var data = await _unitOfWork.Cliente.AddAsync(nuevoRegistro);
            await _unitOfWork.SaveAsync();
            return new Response<int>(data.Id, Constantes.MensajeCreacion);
        }
    }

}
