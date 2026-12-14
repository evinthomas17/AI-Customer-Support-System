using System.ComponentModel.DataAnnotations;

namespace AITicket.Models.DTOs.Auth
{
    public class RegisterCustomerDto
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
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = string.Empty;

        [StringLength(150)]
        public string? CompanyName { get; set; }

        [StringLength(100)]
        public string? Department { get; set; }
    }
}