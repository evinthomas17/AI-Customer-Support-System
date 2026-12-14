using System.ComponentModel.DataAnnotations;

namespace AITicket.Models.DTOs.Product
{
    public class CreateProductDto
    {
        [Required]
        [StringLength(100)]
        public string ProductName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string ProductCode { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(50)]
        public string? Version { get; set; }
    }
}