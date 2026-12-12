
namespace AITicket.Models.Entities
{
    public class Complaint
    {
        public int ComplaintId { get; set; }

        public int CustomerId { get; set; }

        public int ProductId { get; set; }

        public string Subject { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string? ModuleName { get; set; }

        public DateTime ReportedAt { get; set; } = DateTime.UtcNow;

        public bool IsProcessed { get; set; } = false;

        public DateTime? ProcessedAt { get; set; }

        // Navigation properties
        public Customer Customer { get; set; } = null!;

        public Product Product { get; set; } = null!;

        public ICollection<ComplaintAttachment> Attachments { get; set; }
            = new List<ComplaintAttachment>();

        public ICollection<VoiceCall> VoiceCalls { get; set; }
            = new List<VoiceCall>();

        public ComplaintSummary? ComplaintSummary { get; set; }
    }
}
