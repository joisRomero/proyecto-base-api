using FluentValidation;

namespace Application.Features.Usuarios.Commands.ActualizarUsuario
{
    public class ActualizarUsuarioCommandValidator : AbstractValidator<ActualizarUsuarioCommand>
    {
        public ActualizarUsuarioCommandValidator()
        {
            RuleFor(p => p.Id)
              .NotEmpty();

            RuleFor(p => p.Nombre)
               .NotEmpty()
               .MaximumLength(50);

            RuleFor(p => p.Apellido)
                .MaximumLength(50);

            RuleFor(p => p.NombreUsuario)
                .MaximumLength(50)
                .WithName("Nombre de Usuario");

            RuleFor(p => p.Password)
                .MaximumLength(50)
                .WithName("Contraseña");

            RuleFor(p => p.Password)
            .Equal(p => p.ConfirmPassword)
            .WithMessage("La contraseña y la confirmación de la contraseña deben coincidir.");

            RuleFor(p => p.Correo)
                .MaximumLength(100)
                .EmailAddress();
        }
    }
}
