using Application.DTOs.Account;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IAccountService
    {
        Task<TokensAutenticacionDto> ObtenerRefreshToken(string token, string refreshToken, bool ignoreExpiration = false);
        Task<TokensAutenticacionDto> ObtenerTokenAutenticacion(ApplicationUser usuario, IEnumerable<string> listaUrl);
    }
}
