namespace AITicket.Models.DTOs.TeamHead
{
    public class TeamHeadResponseDto
    {
        public int TeamHeadId { get; set; }

        public string UserId { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public int TeamId { get; set; }

        public string TeamName { get; set; } = string.Empty;

        public DateTime AssignedAt { get; set; }
    }
}