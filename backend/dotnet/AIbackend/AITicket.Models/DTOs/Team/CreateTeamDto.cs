using System.ComponentModel.DataAnnotations;

namespace AITicket.Models.DTOs.Team
{
    public class CreateTeamDto
    {
        [Required]
        [RegularExpression(@".*\S.*",
            ErrorMessage = "Team name cannot contain only whitespace.")]
        [StringLength(100)]
        public string TeamName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }
    }
}