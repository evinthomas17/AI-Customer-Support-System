using System.ComponentModel.DataAnnotations;

namespace AITicket.Models.DTOs.Team
{
    public class UpdateTeamDto
    {
        [Required]
        [StringLength(100)]
        public string TeamName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }
    }
}