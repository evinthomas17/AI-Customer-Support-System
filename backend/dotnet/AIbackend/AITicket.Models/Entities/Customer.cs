
namespace AITicket.Models.Entities
{
    public class Customer
    {
        public int CustomerId { get; set; }

        // Linked user account
        public string UserId { get; set; } = string.Empty;

        public string? CompanyName { get; set; }

        public string? Department { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public User User { get; set; } = null!;

        public ICollection<Complaint> Complaints { get; set; }
            = new List<Complaint>();
    }
}
