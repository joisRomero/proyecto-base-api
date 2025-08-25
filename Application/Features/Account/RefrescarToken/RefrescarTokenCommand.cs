using Application.Common.Wrappers;
using Application.DTOs.Account;
using Application.Interfaces;
using MediatR;

namespace Application.Features.Account.Commands.RefrescarToken
{
    public class RefrescarTokenCommand: IRequest<Response<TokensAutenticacionDto>>
    {
        public string? TokenCaducado { get; set; }
        public string? RefreshToken { get; set; }
    }

    public class RefrescarTokenCommandHanlder : IRequestHandler<RefrescarTokenCommand, Response<TokensAutenticacionDto>>
    {
        private readonly IAccountService _accountService;

        public RefrescarTokenCommandHanlder(IAccountService accountService)
        {
            _accountService = accountService;
        }

        public async Task<Response<TokensAutenticacionDto>> Handle(RefrescarTokenCommand request, CancellationToken cancellationToken)
        {
            var result = await _accountService.ObtenerRefreshToken(request.TokenCaducado, request.RefreshToken, ignoreExpiration: true);
           
            return new Response<TokensAutenticacionDto>(result);
        }
    }
}
