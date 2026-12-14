using System.ComponentModel.DataAnnotations;

namespace AITicket.Models.DTOs.Customer
{
    public class UpdateCustomerDto
    {
        [StringLength(150)]
        public string? CompanyName { get; set; }

        [StringLength(100)]
        public string? Department { get; set; }
    }
}