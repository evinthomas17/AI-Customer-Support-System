using System.ComponentModel.DataAnnotations;

namespace AITicket.Models.DTOs.User
{
    public class UpdateUserDto
    {
        [Required]
        [StringLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Phone]
        public string? PhoneNumber { get; set; }
    }
}