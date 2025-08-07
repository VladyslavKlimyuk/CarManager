using CarManager.Domain.Entities;
using CarManager.Domain.Enums;

namespace CarManager.Application.DTOs
{
    public class CarDto
    {
        public Guid Id { get; set; }
        public string Brand { get; set; } = null!;
        public string Model { get; set; } = null!;
        public int Year { get; set; }
        public decimal Price { get; set; }
        public string Color { get; set; } = null!;
        public string LicensePlate { get; set; } = string.Empty;
        public string Description { get; set; } = null!;
        public string? ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastUpdatedAt { get; set; }
        public string OwnerId { get; set; } = null!;
        public EngineType EngineType { get; set; }
        public TransmissionType TransmissionType { get; set; }
        public FuelType FuelType { get; set; }
        public BodyType BodyType { get; set; }
        public int Mileage { get; set; }
        public string Condition { get; set; } = null!;
        public string? VIN { get; set; }
        public bool IsSold { get; set; }
        public string? BuyerId { get; set; }
        public ApplicationUser? Buyer { get; set; }
        public DateTime? SoldAt { get; set; }
    }
}
