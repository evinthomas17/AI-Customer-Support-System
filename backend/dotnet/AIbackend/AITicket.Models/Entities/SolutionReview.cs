
namespace AITicket.Models.Entities
{
    public class SolutionReview
    {
        public int SolutionReviewId { get; set; }

        public int TicketId { get; set; }

        // Technician who submitted this solution.
        public int TechnicianId { get; set; }

        // Team Head responsible for reviewing this solution.
        public int ReviewedByTeamHeadId { get; set; }

        public string SolutionDescription { get; set; } = string.Empty;

        // Pending, Approved or Rejected.
        public string ReviewStatus { get; set; } = "Pending";

        public string? ReviewRemarks { get; set; }

        public DateTime SubmittedAt { get; set; }

        public DateTime? ReviewedAt { get; set; }

        // Navigation properties
        public Ticket Ticket { get; set; } = null!;

        public Technician Technician { get; set; } = null!;

        public TeamHead ReviewedByTeamHead { get; set; } = null!;
    }
}
