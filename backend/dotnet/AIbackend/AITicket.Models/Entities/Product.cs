
namespace AITicket.Models.Entities
{
    public class Product
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string ProductCode { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? Version { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Complaint> Complaints { get; set; }
            = new List<Complaint>();
    }
}
