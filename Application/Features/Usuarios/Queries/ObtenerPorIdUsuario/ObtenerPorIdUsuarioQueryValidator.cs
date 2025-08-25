using FluentValidation;

namespace Application.Features.Usuarios.Queries.ObtenerPorIdUsuario
{
    public class ObtenerPorIdUsuarioQueryValidator : AbstractValidator<ObtenerPorIdUsuarioQuery>
    {
        public ObtenerPorIdUsuarioQueryValidator()
        {
            RuleFor(p => p.Id)
             .NotEmpty();
        }
    }
}
