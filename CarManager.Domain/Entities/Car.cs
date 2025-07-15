namespace CarManager.Domain.Entities
{
    public class Car
    {
        public Guid Id { get; set; }
        public string Brand { get; set; } = null!;
        public string Model { get; set; } = null!;
        public int Year { get; set; }
        public decimal Price { get; set; }
        public string Color { get; set; } = null!;
        public string LicensePlate { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string? ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;
        public string OwnerId { get; set; } = null!;
        public ApplicationUser Owner { get; set; } = null!;
        public string EngineType { get; set; } = null!;
        public string TransmissionType { get; set; } = null!;
        public string FuelType { get; set; } = null!;
        public int Mileage { get; set; }
        public string Condition { get; set; } = null!;
        public string? VIN { get; set; }
    }
}
