using FluentValidation;

namespace Application.Features.Usuarios.Queries.ObtenerTodoUsuario
{
    public class ObtenerTodoUsuarioQueryValidator : AbstractValidator<ObtenerTodoUsuarioQuery>
    {
        public ObtenerTodoUsuarioQueryValidator()
        {
            RuleFor(p => p.PageNumber)
             .NotEmpty();
            RuleFor(p => p.PageSize)
             .NotEmpty();
        }
    }
}
