using FluentValidation;

namespace Application.Features.Account.Commands.AutenticacionUsuario
{
    public class AutenticacionUsuarioValidator : AbstractValidator<AutenticacionUsuarioCommand>
    {
        public AutenticacionUsuarioValidator()
        {
            RuleFor(p => p.Email)
             .NotEmpty()
             .MaximumLength(100);

            RuleFor(p => p.Password)
                .NotEmpty()
                .MaximumLength(50);
        }
    }
}
