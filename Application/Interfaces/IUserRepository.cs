using Application.DTOs.Account;

namespace Application.Interfaces
{
    public interface IUserRepository
    {
        Task<ObtenerMenuResponseDto> ObtenerMenus(string rol);
    }
}
