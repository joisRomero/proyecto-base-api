using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Clientes.Commands.CrearClienteCommand
{
    public class CrearClienteCommandValidator : AbstractValidator<CrearClienteCommand>
    {
        public CrearClienteCommandValidator()
        {
            RuleFor(p => p.Nombres)
               .NotEmpty()
               .MaximumLength(70);

            RuleFor(p => p.Email)
                .MaximumLength(100)
                .EmailAddress();

            RuleFor(p => p.Telefono)
                .MinimumLength(5)
                .MaximumLength(15)
                .WithName("Teléfono");
        }
    }
}
