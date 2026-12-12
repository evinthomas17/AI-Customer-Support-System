
namespace AITicket.Models.Entities
{
    public class Team
    {
        public int TeamId { get; set; }

        public string TeamName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public TeamHead? TeamHead { get; set; }

        public ICollection<Technician> Technicians { get; set; }
            = new List<Technician>();
    }
}
