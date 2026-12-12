using System.ComponentModel.DataAnnotations;

namespace AITicket.Models.Entities
{
    public class ComplaintAttachment
    {
        [Key]
        public int AttachmentId { get; set; }

        public int ComplaintId { get; set; }

        public string FileName { get; set; } = string.Empty;

        public string FilePath { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;

        public long FileSize { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public Complaint Complaint { get; set; } = null!;
    }
}
