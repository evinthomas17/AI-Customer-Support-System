
namespace AITicket.Models.Entities
{
    public class Notification
    {
        public int NotificationId { get; set; }

        public string UserId { get; set; } = string.Empty;

        public int? TicketId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public string NotificationType { get; set; } = string.Empty;

        public bool IsRead { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ReadAt { get; set; }

        // Navigation property
        public Ticket? Ticket { get; set; }
    }
}
