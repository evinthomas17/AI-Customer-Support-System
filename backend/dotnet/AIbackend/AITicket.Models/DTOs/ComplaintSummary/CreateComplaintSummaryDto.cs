
using System.ComponentModel.DataAnnotations;

namespace AITicket.Models.DTOs.ComplaintSummary
{
    public class CreateComplaintSummaryDto
    {
        [Required]
        [StringLength(5000)]
        public string IssueSummary { get; set; } = string.Empty;

        [StringLength(3000)]
        public string? RootCause { get; set; }

        [StringLength(3000)]
        public string? SuggestedSolution { get; set; }

        [StringLength(50)]
        public string? Priority { get; set; }

        [StringLength(100)]
        public string? Category { get; set; }
    }
}
