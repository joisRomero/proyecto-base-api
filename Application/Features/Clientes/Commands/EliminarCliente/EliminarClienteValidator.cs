using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Clientes.Commands.EliminarClienteCommand
{
    public class EliminarClienteValidator : AbstractValidator<EliminarClienteCommand>
    {
        public EliminarClienteValidator()
        {
            RuleFor(p => p.Id)
             .NotEmpty();
        }
    }
}
