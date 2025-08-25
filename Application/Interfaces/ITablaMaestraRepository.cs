using Application.DTOs.Common;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface ITablaMaestraRepository
    {
        Task<IEnumerable<ComboDto>> ObtenerCombo(int id);
    }
}
