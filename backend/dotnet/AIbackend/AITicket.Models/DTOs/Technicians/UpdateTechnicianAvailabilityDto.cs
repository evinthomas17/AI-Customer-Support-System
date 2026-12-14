using System.ComponentModel.DataAnnotations;

namespace AITicket.Models.DTOs.Technicians
{
    public class UpdateTechnicianDto
    {
        [StringLength(150)]
        public string? Specialization { get; set; }

        public int? TeamId { get; set; }
    }
}