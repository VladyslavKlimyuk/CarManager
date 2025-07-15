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
        }
    }
}
