
using Microsoft.AspNetCore.Identity;

namespace AITicket.Models.Entities
{
    public class User : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Role-specific profiles
        public Customer? Customer { get; set; }

        public TeamHead? TeamHead { get; set; }

        public Technician? Technician { get; set; }
    }
}
