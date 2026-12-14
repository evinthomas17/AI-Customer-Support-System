namespace AITicket.Models.DTOs.Ticket
{
    public class TicketHistoryResponseDto
    {
        public int TicketHistoryId { get; set; }

        public string PreviousStatus { get; set; } = string.Empty;

        public string NewStatus { get; set; } = string.Empty;

        public string ChangedByUserId { get; set; } = string.Empty;

        public string? Remarks { get; set; }

        public DateTime ChangedAt { get; set; }
    }
}