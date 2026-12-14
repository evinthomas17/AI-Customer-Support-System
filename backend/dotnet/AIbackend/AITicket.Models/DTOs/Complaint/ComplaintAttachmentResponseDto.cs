namespace AITicket.Models.DTOs.Complaint
{
    public class ComplaintAttachmentResponseDto
    {
        public int AttachmentId { get; set; }

        public string FileName { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;

        public long FileSize { get; set; }

        public DateTime UploadedAt { get; set; }
    }
}