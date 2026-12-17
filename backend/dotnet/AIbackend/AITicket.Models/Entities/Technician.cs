
namespace AITicket.Models.Entities
{
    public class Technician
    {
        public int TechnicianId { get; set; }

        public string UserId { get; set; } = string.Empty;

        public int TeamId { get; set; }

        public string? Specialization { get; set; }

        public bool IsAvailable { get; set; } = true;

        public DateTime JoinedAt { get; set; }

        // Relationships
        public User User { get; set; } = null!;

        public Team Team { get; set; } = null!;

        public ICollection<TicketAssignment> TicketAssignments { get; set; }
            = new List<TicketAssignment>();
    }
}
