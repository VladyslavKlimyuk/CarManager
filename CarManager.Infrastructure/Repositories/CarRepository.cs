using CarManager.Application.Interfaces.Repositories;
using CarManager.Domain.Entities;
using CarManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CarManager.Infrastructure.Repositories
{
    public class CarRepository : ICarRepository
    {
        private readonly CarManagerDbContext _context;

        public CarRepository(CarManagerDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Car>> GetAllAsync() =>
            await _context.Cars.ToListAsync();

        public async Task<Car?> GetByIdAsync(Guid id) =>
            await _context.Cars.FindAsync(id);

        public async Task AddAsync(Car car)
        {
            _context.Cars.Add(car);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Car car)
        {
            _context.Cars.Update(car);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Car car)
        {
            _context.Cars.Remove(car);
            await _context.SaveChangesAsync();
        }
    }
}
