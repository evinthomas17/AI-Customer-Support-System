
namespace AITicket.Models.DTOs.Ticket
{
    public class TicketAssignmentResponseDto
    {
        public int TicketAssignmentId { get; set; }

        public int TechnicianId { get; set; }

        public string TechnicianName { get; set; } = string.Empty;

        public int AssignedByTeamHeadId { get; set; }

        public string TeamHeadName { get; set; } = string.Empty;

        public DateTime AssignedAt { get; set; }

        public DateTime? UnassignedAt { get; set; }

        public string? Remarks { get; set; }
    }
}
