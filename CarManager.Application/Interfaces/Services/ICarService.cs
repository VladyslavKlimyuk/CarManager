using CarManager.Application.DTOs;

namespace CarManager.Application.Interfaces.Services
{
    public interface ICarService
    {
        Task<List<CarDto>> GetAllAsync();
        Task<CarDto?> GetByIdAsync(Guid id);
        Task<Guid> CreateAsync(CarDto dto);
        Task<bool> UpdateAsync(CarDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<IEnumerable<CarDto>> GetCarsByBuyerIdAsync(string buyerId);
        Task<bool> BuyCarAsync(Guid id, string buyerId);
    }
}
