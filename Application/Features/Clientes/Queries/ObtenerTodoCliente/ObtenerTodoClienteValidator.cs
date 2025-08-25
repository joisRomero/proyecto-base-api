using FluentValidation;

namespace Application.Features.Clientes.Queries.ObtenerTodoCliente
{
    public class ObtenerTodoClienteValidator : AbstractValidator<ObtenerTodoClienteQuery>
    {
        public ObtenerTodoClienteValidator()
        {
            RuleFor(p => p.PageNumber)
             .NotEmpty();

            RuleFor(p => p.PageSize)
             .NotEmpty();
        }

    }
}
