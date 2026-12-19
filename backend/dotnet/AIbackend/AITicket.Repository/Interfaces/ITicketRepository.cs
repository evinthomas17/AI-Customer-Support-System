
using AITicket.Models.Entities;

namespace AITicket.Repository.Interfaces
{
    public interface ITicketRepository : IGenericRepository<Ticket>
    {
        Task<Ticket?> GetTicketWithDetailsAsync(int ticketId);

        Task<Ticket?> GetByTicketNumberAsync(string ticketNumber);

        Task<Ticket?> GetByComplaintIdAsync(int complaintId);

        Task<IEnumerable<Ticket>> GetTicketsByStatusAsync(string status);

        Task<IEnumerable<Ticket>> GetCustomerTicketsAsync(string customerUserId);

        Task<IEnumerable<Ticket>> GetTeamTicketsAsync(int teamId);

        Task<IEnumerable<Ticket>> GetTechnicianTicketsAsync(int technicianId);
    }
}
