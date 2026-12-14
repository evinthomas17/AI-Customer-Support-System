using System.ComponentModel.DataAnnotations;

namespace AITicket.Models.DTOs.Ticket
{
    public class UpdateTicketStatusDto
    {
        [Required]
        [StringLength(50)]
        public string NewStatus { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Remarks { get; set; }
    }
}