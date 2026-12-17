namespace AITicket.Models.DTOs.VoiceCalls
{
    public class UpdateVoiceCallDto
    {
        public string CallStatus { get; set; } = string.Empty;

        public DateTime? EndedAt { get; set; }

        public string? RecordingUrl { get; set; }
    }
}