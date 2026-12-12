
namespace AITicket.Models.Entities
{
    public class Technician
    {
        public int TechnicianId { get; set; }

        // Linked user account
        public string UserId { get; set; } = string.Empty;

        // Support team
        public int TeamId { get; set; }

        public string? Specialization { get; set; }

        public bool IsAvailable { get; set; } = true;

        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public User User { get; set; } = null!;

        public Team Team { get; set; } = null!;
    }
}
