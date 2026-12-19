
using System.ComponentModel.DataAnnotations;

namespace AITicket.Models.DTOs.Complaint
{
    public class UpdateComplaintDto
    {
        [Required]
        [RegularExpression(@".*\S.*",
            ErrorMessage = "Subject cannot contain only whitespace.")]
        [StringLength(200)]
        public string Subject { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@".*\S.*",
            ErrorMessage = "Description cannot contain only whitespace.")]
        [StringLength(3000)]
        public string Description { get; set; } = string.Empty;

        [StringLength(150)]
        public string? ModuleName { get; set; }
    }
}
