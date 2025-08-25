using Application.Common.Exceptions;
using Application.Common.Wrappers;
using Application.DTOs.Cliente;
using Application.Interfaces;
using AutoMapper;
using MediatR;

namespace Application.Features.Clientes.Queries.ObtenerPorIdCliente
{
    public class ObtenerPorIdClienteQuery : IRequest<Response<ClienteDto>>
    {
        public int Id { get; set; }
    }

    public class ObtenerPorIdClienteQueryHandler(IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<ObtenerPorIdClienteQuery, Response<ClienteDto>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

        public async Task<Response<ClienteDto>> Handle(ObtenerPorIdClienteQuery request, CancellationToken cancellationToken)
        {
            var cliente = await _unitOfWork.Cliente.GetByIdAsync(request.Id) 
                ?? throw new ApiException($"Registro no encontrado para el id {request.Id}");

            var dto = _mapper.Map<ClienteDto>(cliente); 
            return new Response<ClienteDto>(dto);
        }
    }
}
