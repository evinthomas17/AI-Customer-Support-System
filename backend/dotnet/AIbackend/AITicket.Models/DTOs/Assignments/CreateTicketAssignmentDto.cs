
using System.ComponentModel.DataAnnotations;

namespace AITicket.Models.DTOs.Assignments
{
    public class CreateTicketAssignmentDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int TechnicianId { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }
    }
}
