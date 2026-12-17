
using System.ComponentModel.DataAnnotations;

namespace AITicket.Models.DTOs.Solutions
{
    public class SubmitSolutionDto
    {
        [Required]
        [StringLength(3000, MinimumLength = 10)]
        public string SolutionDescription { get; set; } = string.Empty;
    }
}
