namespace AITicket.Models.DTOs.ConversationMessages
{
    public class ConversationMessageResponseDto
    {
        public int ConversationMessageId { get; set; }

        public int VoiceCallId { get; set; }

        public string Speaker { get; set; } = string.Empty;

        public string MessageText { get; set; } = string.Empty;

        public DateTime Timestamp { get; set; }
    }
}