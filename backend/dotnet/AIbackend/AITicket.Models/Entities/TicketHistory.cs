
namespace AITicket.Models.Entities
{
    public class TicketHistory
    {
        public int TicketHistoryId { get; set; }

        public int TicketId { get; set; }

        public string PreviousStatus { get; set; } = string.Empty;

        public string NewStatus { get; set; } = string.Empty;

        public string ChangedByUserId { get; set; } = string.Empty;

        public string? Remarks { get; set; }
        
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public Ticket Ticket { get; set; } = null!;
    }
}
