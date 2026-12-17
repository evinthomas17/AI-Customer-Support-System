
using System.ComponentModel.DataAnnotations;

namespace AITicket.Models.Entities
{
    public class TicketAssignment
    {
        public int TicketAssignmentId { get; set; }

        public int TicketId { get; set; }

        public int TechnicianId { get; set; }

        public int AssignedByTeamHeadId { get; set; }

        public DateTime AssignedAt { get; set; }

        public DateTime? UnassignedAt { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }

        // Navigation properties
        public Ticket Ticket { get; set; } = null!;

        public Technician Technician { get; set; } = null!;

        public TeamHead AssignedByTeamHead { get; set; } = null!;
    }
}
