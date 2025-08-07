using CarManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace CarManager.Infrastructure.Persistence
{
    public class CarManagerDbContext : IdentityDbContext<ApplicationUser>
    {
        public CarManagerDbContext(DbContextOptions<CarManagerDbContext> options)
            : base(options)
        {
        }

        public DbSet<Car> Cars => Set<Car>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Car>(entity =>
            {
                entity.Property(e => e.EngineType)
                    .HasConversion<string>();

                entity.Property(e => e.TransmissionType)
                    .HasConversion<string>();

                entity.Property(e => e.FuelType)
                    .HasConversion<string>();

                entity.Property(e => e.BodyType)
                    .HasConversion<string>();
            });

            modelBuilder.Entity<Car>()
                .HasOne(c => c.Buyer)
                .WithMany()
                .HasForeignKey(c => c.BuyerId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
