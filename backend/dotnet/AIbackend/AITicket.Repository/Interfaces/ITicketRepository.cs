using AITicket.Models.Entities;

namespace AITicket.Repository.Interfaces
{
    public interface ITicketRepository : IGenericRepository<Ticket>
    {
        Task<Ticket?> GetTicketWithDetailsAsync(int ticketId);

        Task<Ticket?> GetByTicketNumberAsync(string ticketNumber);

        Task<IEnumerable<Ticket>> GetTicketsByStatusAsync(string status);

        Task<IEnumerable<Ticket>> GetTeamTicketsAsync(int teamId);

        Task<IEnumerable<Ticket>> GetTechnicianTicketsAsync(int technicianId);
    }
}