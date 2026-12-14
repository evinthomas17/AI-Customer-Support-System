namespace AITicket.Models.DTOs.Team
{
    public class TeamResponseDto
    {
        public int TeamId { get; set; }

        public string TeamName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}