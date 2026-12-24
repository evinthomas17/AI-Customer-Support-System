
namespace AITicket.Models.DTOs.ComplaintSummary
{
    public class ComplaintSummaryResponseDto
    {
        public int ComplaintSummaryId { get; set; }

        public int ComplaintId { get; set; }

        public string IssueSummary { get; set; } = string.Empty;

        public string? RootCause { get; set; }

        public string? SuggestedSolution { get; set; }

        public string? Priority { get; set; }

        public string? Category { get; set; }

        public DateTime GeneratedAt { get; set; }
    }
}
