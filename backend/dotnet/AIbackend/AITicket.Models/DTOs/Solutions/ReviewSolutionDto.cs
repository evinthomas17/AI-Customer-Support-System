
using System.ComponentModel.DataAnnotations;

namespace AITicket.Models.DTOs.Solutions
{
    public class ReviewSolutionDto
    {
        [Required]
        [RegularExpression(
            "^(Approved|Rejected)$",
            ErrorMessage = "Review status must be Approved or Rejected.")]
        public string ReviewStatus { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? ReviewRemarks { get; set; }
    }
}
