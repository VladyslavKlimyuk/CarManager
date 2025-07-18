using AutoMapper;
using CarManager.Application.DTOs;
using CarManager.Application.Interfaces.Services;
using CarManager.Domain.Entities;
using CarManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CarManager.Infrastructure.Services;

public class CarService : ICarService
{
    private readonly CarManagerDbContext _context;
    private readonly IMapper _mapper;

    public CarService(CarManagerDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<CarDto>> GetAllAsync()
    {
        var cars = await _context.Cars.ToListAsync();
        return _mapper.Map<List<CarDto>>(cars);
    }

    public async Task<CarDto?> GetByIdAsync(Guid id)
    {
        var car = await _context.Cars.FindAsync(id);
        return car == null ? null : _mapper.Map<CarDto>(car);
    }

    public async Task<Guid> CreateAsync(CarDto dto)
    {
        var car = _mapper.Map<Car>(dto);
        car.Id = Guid.NewGuid();
        car.CreatedAt = DateTime.UtcNow;
        car.LastUpdatedAt = DateTime.UtcNow;

        _context.Cars.Add(car);
        await _context.SaveChangesAsync();
        return car.Id;
    }

    public async Task<bool> UpdateAsync(CarDto dto)
    {
        var car = await _context.Cars.FindAsync(dto.Id);
        if (car == null) return false;

        _mapper.Map(dto, car);
        car.LastUpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var car = await _context.Cars.FindAsync(id);
        if (car == null) return false;

        _context.Cars.Remove(car);
        await _context.SaveChangesAsync();
        return true;
    }
}
