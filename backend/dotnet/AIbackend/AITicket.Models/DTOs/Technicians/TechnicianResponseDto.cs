namespace AITicket.Models.DTOs.Technicians
{
    public class TechnicianResponseDto
    {
        public int TechnicianId { get; set; }

        public string UserId { get; set; } = string.Empty;

        public string TechnicianName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? Specialization { get; set; }

        public int TeamId { get; set; }

        public string TeamName { get; set; } = string.Empty;

        public bool IsAvailable { get; set; }

        public DateTime JoinedAt { get; set; }
    }
}