
using AITicket.Models.Entities;

namespace AITicket.Repository.Interfaces
{
    public interface ITicketAssignmentRepository
        : IGenericRepository<TicketAssignment>
    {
        Task<IEnumerable<TicketAssignment>> GetTicketAssignmentsAsync(
            int ticketId);

        Task<IEnumerable<TicketAssignment>> GetTechnicianAssignmentsAsync(
            int technicianId);

        Task<TicketAssignment?> GetActiveAssignmentAsync(
            int ticketId);
    }
}
