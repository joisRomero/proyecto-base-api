using FluentValidation;

namespace Application.Features.Clientes.Commands.ActualizarClienteCommand
{
    public class ActualizarClienteValidator : AbstractValidator<ActualizarClienteCommand>
    {
        public ActualizarClienteValidator()
        {
            RuleFor(p => p.Id)
              .NotEmpty();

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
