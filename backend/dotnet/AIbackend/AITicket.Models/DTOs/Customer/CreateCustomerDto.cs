using System.ComponentModel.DataAnnotations;

namespace AITicket.Models.DTOs.Customer
{
    public class CreateCustomerDto
    {
        [StringLength(150)]
        public string? CompanyName { get; set; }

        [StringLength(100)]
        public string? Department { get; set; }
    }
}