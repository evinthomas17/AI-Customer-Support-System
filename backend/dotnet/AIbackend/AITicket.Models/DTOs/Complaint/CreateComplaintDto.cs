using System.ComponentModel.DataAnnotations;

namespace AITicket.Models.DTOs.Complaint
{
    public class CreateComplaintDto
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [StringLength(200)]
        public string Subject { get; set; } = string.Empty;

        [Required]
        [StringLength(3000)]
        public string Description { get; set; } = string.Empty;

        [StringLength(150)]
        public string? ModuleName { get; set; }
    }
}