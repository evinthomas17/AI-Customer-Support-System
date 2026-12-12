
namespace AITicket.Models.Entities
{
    public class VoiceCall
    {
        public int VoiceCallId { get; set; }

        public int ComplaintId { get; set; }

        public string CallProvider { get; set; } = string.Empty;

        public string? ProviderCallId { get; set; }

        public string CallStatus { get; set; } = "Initiated";

        public DateTime StartedAt { get; set; }

        public DateTime? EndedAt { get; set; }

        public string? RecordingUrl { get; set; }

        // Navigation properties
        public Complaint Complaint { get; set; } = null!;

        public ICollection<ConversationMessage> ConversationMessages
        { get; set; } = new List<ConversationMessage>();
    }
}
