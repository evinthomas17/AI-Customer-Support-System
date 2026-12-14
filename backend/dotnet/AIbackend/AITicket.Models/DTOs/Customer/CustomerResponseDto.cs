namespace AITicket.Models.DTOs.Customer
{
    public class CustomerResponseDto
    {
        public int CustomerId { get; set; }

        public string? CompanyName { get; set; }

        public string? Department { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}