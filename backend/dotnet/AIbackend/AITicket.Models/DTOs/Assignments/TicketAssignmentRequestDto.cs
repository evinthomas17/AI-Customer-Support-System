
using System.ComponentModel.DataAnnotations;

namespace AITicket.Models.DTOs.Assignments
{
    public class TicketAssignmentRequestDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int NewTechnicianId { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }
    }
}
