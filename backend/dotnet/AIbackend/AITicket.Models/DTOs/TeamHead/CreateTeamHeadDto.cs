using System.ComponentModel.DataAnnotations;

namespace AITicket.Models.DTOs.TeamHead
{
    public class CreateTeamHeadDto
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue)]
        public int TeamId { get; set; }
    }
}