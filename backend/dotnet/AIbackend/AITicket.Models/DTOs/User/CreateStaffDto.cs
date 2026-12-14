using System.ComponentModel.DataAnnotations;

namespace AITicket.Models.DTOs.User
{
    public class CreateStaffDto
    {
        [Required]
        [StringLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = string.Empty;

        // Required when creating a Team Head or Technician.
        public int? TeamId { get; set; }

        // Required when creating a Technician.
        [StringLength(150)]
        public string? Specialization { get; set; }
    }
}