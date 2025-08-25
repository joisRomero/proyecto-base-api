using Domain.Entities;

namespace Application.Interfaces
{
    public interface IUserService
    {
        public Task<ApplicationUser> GetAuthenticatedUserAsync();
        string GetAuthenticatedUserName();
    }
}
