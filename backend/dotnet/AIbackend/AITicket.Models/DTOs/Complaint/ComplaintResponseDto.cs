namespace AITicket.Models.DTOs.Complaint
{
    public class ComplaintResponseDto
    {
        public int ComplaintId { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string Subject { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string? ModuleName { get; set; }

        public DateTime ReportedAt { get; set; }

        public bool IsProcessed { get; set; }

        public DateTime? ProcessedAt { get; set; }

        public List<ComplaintAttachmentResponseDto> Attachments { get; set; }
            = new();
    }
}