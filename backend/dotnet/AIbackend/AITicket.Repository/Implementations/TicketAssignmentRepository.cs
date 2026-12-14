using AITicket.Data.Context;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AITicket.Repository.Implementations
{
    public class TicketAssignmentRepository
        : GenericRepository<TicketAssignment>, ITicketAssignmentRepository
    {
        public TicketAssignmentRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public async Task<IEnumerable<TicketAssignment>> GetTicketAssignmentsAsync(int ticketId)
        {
            return await _dbSet
                .Where(a => a.TicketId == ticketId)
                .Include(a => a.Technician)
                    .ThenInclude(t => t.User)
                .Include(a => a.AssignedByTeamHead)
                    .ThenInclude(h => h.User)
                .OrderByDescending(a => a.AssignedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<TicketAssignment>> GetTechnicianAssignmentsAsync(int technicianId)
        {
            return await _dbSet
                .Where(a => a.TechnicianId == technicianId)
                .Include(a => a.Ticket)
                .Where(a => a.UnassignedAt == null)
                .OrderByDescending(a => a.AssignedAt)
                .ToListAsync();
        }

        public async Task<TicketAssignment?> GetActiveAssignmentAsync(int ticketId)
        {
            return await _dbSet
                .Where(a => a.TicketId == ticketId && a.UnassignedAt == null)
                .Include(a => a.Technician)
                    .ThenInclude(t => t.User)
                .Include(a => a.AssignedByTeamHead)
                    .ThenInclude(h => h.User)
                .FirstOrDefaultAsync();
        }
    }
}