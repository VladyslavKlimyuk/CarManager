using AutoMapper;
using CarManager.Application.DTOs;
using CarManager.Application.Interfaces.Services;
using CarManager.Domain.Entities;
using CarManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using CarManager.Application.Interfaces.Repositories;

namespace CarManager.Infrastructure.Services;

public class CarService : ICarService
{
    private readonly CarManagerDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICarRepository _carRepository;

    public CarService(CarManagerDbContext context, IMapper mapper, ICarRepository carRepository)
    {
        _context = context;
        _mapper = mapper;
        _carRepository = carRepository;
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
        var existingCar = await _context.Cars.FirstOrDefaultAsync(c => c.Id == dto.Id);
        if (existingCar == null) return false;

        existingCar.Brand = dto.Brand;
        existingCar.Model = dto.Model;
        existingCar.Year = dto.Year;
        existingCar.Color = dto.Color;
        existingCar.BodyType = dto.BodyType;
        existingCar.EngineType = dto.EngineType;
        existingCar.TransmissionType = dto.TransmissionType;
        existingCar.Mileage = dto.Mileage;
        existingCar.Price = dto.Price;
        existingCar.LicensePlate = dto.LicensePlate;
        existingCar.Description = dto.Description;
        existingCar.LastUpdatedAt = DateTime.UtcNow;

        existingCar.BuyerId = dto.BuyerId;
        existingCar.IsSold = dto.IsSold;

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

    public async Task<IEnumerable<CarDto>> GetCarsByBuyerIdAsync(string buyerId)
    {
        var cars = await _carRepository.GetAllAsync();
        return cars.Where(c => c.BuyerId == buyerId)
                   .Select(c => _mapper.Map<CarDto>(c));
    }

    public async Task<bool> BuyCarAsync(Guid carId, string buyerId)
    {
        var car = await _context.Cars.FindAsync(carId);
        if (car == null || car.IsSold) return false;

        car.BuyerId = buyerId;
        car.IsSold = true;
        car.LastUpdatedAt = DateTime.UtcNow;

        _context.Cars.Update(car);
        await _context.SaveChangesAsync();

        return true;
    }

}
