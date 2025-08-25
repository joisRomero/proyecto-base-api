using Application.Common.Wrappers;
using Application.DTOs.Cliente;
using Application.Interfaces;
using MediatR;

namespace Application.Features.Clientes.Queries.ObtenerTodoCliente
{
    public class ObtenerTodoClienteQuery : IRequest<PagedResponse<IEnumerable<ClienteDto>>>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string? Busqueda { get; set; }
    }

    public class ObtenerTodoClienteQueryHandler : IRequestHandler<ObtenerTodoClienteQuery, PagedResponse<IEnumerable<ClienteDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public ObtenerTodoClienteQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResponse<IEnumerable<ClienteDto>>> Handle(ObtenerTodoClienteQuery request, CancellationToken cancellationToken)
        {
            var result = await _unitOfWork.Cliente.ObtenerTodo(request.PageSize, request.PageNumber, request.Busqueda);
            return new PagedResponse<IEnumerable<ClienteDto>>(result.Data, request.PageNumber, request.PageSize, result.TotalRecord);
        }
    }
}
