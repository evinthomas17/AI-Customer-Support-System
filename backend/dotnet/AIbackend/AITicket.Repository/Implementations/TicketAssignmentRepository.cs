
using AITicket.Data.Context;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AITicket.Repository.Implementations
{
    public class TicketAssignmentRepository
        : GenericRepository<TicketAssignment>,
          ITicketAssignmentRepository
    {
        public TicketAssignmentRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        // Get all assignments associated with a ticket.
        public async Task<IEnumerable<TicketAssignment>>
            GetTicketAssignmentsAsync(int ticketId)
        {
            return await _context.TicketAssignments
                .Where(a => a.TicketId == ticketId)
                .Include(a => a.Technician)
                    .ThenInclude(t => t.User)
                .Include(a => a.AssignedByTeamHead)
                    .ThenInclude(th => th.User)
                .OrderByDescending(a => a.AssignedAt)
                .ToListAsync();
        }

        // Get assignment history for a technician.
        public async Task<IEnumerable<TicketAssignment>>
            GetTechnicianAssignmentsAsync(int technicianId)
        {
            return await _context.TicketAssignments
                .Where(a => a.TechnicianId == technicianId)
                .Include(a => a.Technician)
                    .ThenInclude(t => t.User)
                .Include(a => a.AssignedByTeamHead)
                    .ThenInclude(th => th.User)
                .Include(a => a.Ticket)
                .OrderByDescending(a => a.AssignedAt)
                .ToListAsync();
        }

        // Retrieve the current active assignment for a ticket.
        public async Task<TicketAssignment?>
            GetActiveAssignmentAsync(int ticketId)
        {
            return await _context.TicketAssignments
                .Include(a => a.Technician)
                    .ThenInclude(t => t.User)
                .FirstOrDefaultAsync(a =>
                    a.TicketId == ticketId &&
                    a.UnassignedAt == null);
        }
    }
}
