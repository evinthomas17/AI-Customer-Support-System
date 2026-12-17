
namespace AITicket.Models.Entities
{
    public class TeamHead
    {
        public int TeamHeadId { get; set; }

        public string UserId { get; set; } = string.Empty;

        public int TeamId { get; set; }

        public DateTime AssignedAt { get; set; }

        // Relationships
        public User User { get; set; } = null!;

        public Team Team { get; set; } = null!;

        public ICollection<TicketAssignment> TicketAssignments { get; set; }
            = new List<TicketAssignment>();

        public ICollection<SolutionReview> SolutionReviews { get; set; }
            = new List<SolutionReview>();
    }
}
