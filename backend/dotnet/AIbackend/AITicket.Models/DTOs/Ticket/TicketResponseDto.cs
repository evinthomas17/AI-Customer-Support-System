
namespace AITicket.Models.DTOs.Ticket
{
    public class TicketResponseDto
    {
        public int TicketId { get; set; }

        public int ComplaintId { get; set; }

        public int TeamId { get; set; }

        public string TicketNumber { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Priority { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public DateTime? ResolvedAt { get; set; }

        public DateTime? ClosedAt { get; set; }

        public List<TicketAssignmentResponseDto> Assignments { get; set; }
            = new();

        public List<TicketHistoryResponseDto> History { get; set; }
            = new();

        public TicketSummaryResponseDto? ComplaintSummary { get; set; }
    }
}
