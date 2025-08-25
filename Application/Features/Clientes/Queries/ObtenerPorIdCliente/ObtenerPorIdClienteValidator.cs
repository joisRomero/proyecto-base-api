using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Clientes.Queries.ObtenerPorIdCliente
{
    public class ObtenerPorIdClienteValidator : AbstractValidator<ObtenerPorIdClienteQuery>
    {
        public ObtenerPorIdClienteValidator()
        {
            RuleFor(p => p.Id)
             .NotEmpty();
        }
    }
}
