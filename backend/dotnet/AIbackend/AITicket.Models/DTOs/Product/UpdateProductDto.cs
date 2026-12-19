using System.ComponentModel.DataAnnotations;

namespace AITicket.Models.DTOs.Product
{
    public class UpdateProductDto
    {
        [Required]
        [RegularExpression(@".*\S.*",
            ErrorMessage = "Product name cannot contain only whitespace.")]
        [StringLength(100)]
        public string ProductName { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@".*\S.*",
            ErrorMessage = "Product code cannot contain only whitespace.")]
        [StringLength(50)]
        public string ProductCode { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(50)]
        public string? Version { get; set; }
    }
}