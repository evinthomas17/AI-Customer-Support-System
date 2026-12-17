
namespace AITicket.Models.Entities
{
    public class Ticket
    {
        public int TicketId { get; set; }

        public int ComplaintId { get; set; }

        public int TeamId { get; set; }

        public string TicketNumber { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Priority { get; set; } = string.Empty;

        public string Status { get; set; } = "Open";

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public DateTime? ResolvedAt { get; set; }

        public DateTime? ClosedAt { get; set; }

        // Relationships
        public Complaint Complaint { get; set; } = null!;

        public Team Team { get; set; } = null!;

        public ICollection<TicketAssignment> Assignments { get; set; }
            = new List<TicketAssignment>();

        public ICollection<TicketHistory> TicketHistories { get; set; }
            = new List<TicketHistory>();

        public ICollection<SolutionReview> SolutionReviews { get; set; }
            = new List<SolutionReview>();
    }
}
