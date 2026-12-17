
namespace AITicket.Models.DTOs.Solutions
{
    public class SolutionReviewResponseDto
    {
        public int SolutionReviewId { get; set; }

        public int TicketId { get; set; }

        public string TechnicianName { get; set; } = string.Empty;

        public string SolutionDescription { get; set; } = string.Empty;

        public string ReviewStatus { get; set; } = string.Empty;

        public string? ReviewRemarks { get; set; }

        public DateTime SubmittedAt { get; set; }

        public DateTime? ReviewedAt { get; set; }
    }
}
