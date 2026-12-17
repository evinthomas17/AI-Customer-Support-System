using AITicket.Models.DTOs.ConversationMessages;

namespace AITicket.Models.DTOs.VoiceCalls
{
    public class VoiceCallResponseDto
    {
        public int VoiceCallId { get; set; }

        public int ComplaintId { get; set; }

        public string CallProvider { get; set; } = string.Empty;

        public string? ProviderCallId { get; set; }

        public string CallStatus { get; set; } = string.Empty;

        public DateTime StartedAt { get; set; }

        public DateTime? EndedAt { get; set; }

        public string? RecordingUrl { get; set; }

        public List<ConversationMessageResponseDto> ConversationMessages
        { get; set; } = new();
    }
}