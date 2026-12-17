namespace AITicket.Models.DTOs.VoiceCalls
{
    public class CreateVoiceCallDto
    {
        public int ComplaintId { get; set; }

        public string CallProvider { get; set; } = string.Empty;

        public string? ProviderCallId { get; set; }

        public string CallStatus { get; set; } = "Initiated";
    }
}