
namespace AITicket.Models.Entities
{
    public class ConversationMessage
    {
        public int ConversationMessageId { get; set; }

        public int VoiceCallId { get; set; }

        public string Speaker { get; set; } = string.Empty;

        public string MessageText { get; set; } = string.Empty;

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        // Navigation property
        public VoiceCall VoiceCall { get; set; } = null!;
    }
}
