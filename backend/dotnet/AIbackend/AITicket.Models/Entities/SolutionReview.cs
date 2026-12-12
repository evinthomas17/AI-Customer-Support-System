
namespace AITicket.Models.Entities
{
    public class SolutionReview
    {
        public int SolutionReviewId { get; set; }

        public int TicketId { get; set; }

        public int ReviewedByTeamHeadId { get; set; }

        public string SolutionDescription { get; set; } = string.Empty;

        public string ReviewStatus { get; set; } = string.Empty;

        public string? ReviewRemarks { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ReviewedAt { get; set; }

        // Navigation properties
        public Ticket Ticket { get; set; } = null!;

        public TeamHead ReviewedByTeamHead { get; set; } = null!;
    }
}
