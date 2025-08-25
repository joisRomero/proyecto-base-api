using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Account.Commands.RefrescarToken
{
    public class RefrescarTokenValidator : AbstractValidator<RefrescarTokenCommand>
    {
        public RefrescarTokenValidator() 
        {
            RuleFor(p => p.TokenCaducado)
                .NotEmpty();

            RuleFor(p => p.RefreshToken)
                .NotEmpty();
        }
    }
}
