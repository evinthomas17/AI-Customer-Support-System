
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace AITicket.Models.DTOs.Complaint
{
    public class UploadComplaintAttachmentDto
    {
        [Required]
        public IFormFile File { get; set; } = null!;
    }
}
