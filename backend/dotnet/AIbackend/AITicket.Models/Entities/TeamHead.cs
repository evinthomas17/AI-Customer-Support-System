
namespace AITicket.Models.Entities
{
    public class TeamHead
    {
        public int TeamHeadId { get; set; }

        // Linked user account
        public string UserId { get; set; } = string.Empty;

        // Team managed by this Team Head
        public int TeamId { get; set; }

        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public User User { get; set; } = null!;

        public Team Team { get; set; } = null!;
    }
}
