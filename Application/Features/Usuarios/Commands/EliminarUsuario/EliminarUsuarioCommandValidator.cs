using FluentValidation;

namespace Application.Features.Usuarios.Commands.EliminarUsuario
{
    public class EliminarUsuarioCommandValidator : AbstractValidator<EliminarUsuarioCommand>
    {
        public EliminarUsuarioCommandValidator()
        {
            RuleFor(p => p.Id)
            .NotEmpty();
        }
    }
}
