using Microsoft.AspNetCore.Identity;

namespace CarManager.Domain.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }

        // Навигационные свойства
    }
}
