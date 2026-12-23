
namespace AITicket.Models.Entities
{
    public class IntegrationOutbox
    {
        public int Id { get; set; }

        public string EventType { get; set; } = string.Empty;

        public string ExternalEventId { get; set; } = string.Empty;

        public string Payload { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending";

        public int RetryCount { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? NextAttemptAt { get; set; }

        public DateTime? ProcessedAt { get; set; }

        public string? LastError { get; set; }
    }
}
