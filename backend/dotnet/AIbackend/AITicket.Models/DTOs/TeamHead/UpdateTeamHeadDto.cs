using System.ComponentModel.DataAnnotations;

namespace AITicket.Models.DTOs.TeamHead
{
    public class UpdateTeamHeadDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int TeamId { get; set; }
    }
}