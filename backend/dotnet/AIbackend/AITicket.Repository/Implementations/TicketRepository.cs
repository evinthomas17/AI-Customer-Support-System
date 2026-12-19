
using AITicket.Data.Context;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AITicket.Repository.Implementations
{
    public class TicketRepository : GenericRepository<Ticket>, ITicketRepository
    {
        public TicketRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public async Task<Ticket?> GetTicketWithDetailsAsync(int ticketId)
        {
            return await _context.Tickets
                .Include(t => t.Team)
                .Include(t => t.Assignments)
                    .ThenInclude(a => a.Technician)
                        .ThenInclude(t => t.User)
                .Include(t => t.Assignments)
                    .ThenInclude(a => a.AssignedByTeamHead)
                        .ThenInclude(th => th.User)
                .Include(t => t.TicketHistories)
                .Include(t => t.Complaint)
                    .ThenInclude(c => c.ComplaintSummary)
                .AsSplitQuery()
                .FirstOrDefaultAsync(t => t.TicketId == ticketId);
        }

        public async Task<Ticket?> GetByTicketNumberAsync(string ticketNumber)
        {
            return await _context.Tickets
                .FirstOrDefaultAsync(t => t.TicketNumber == ticketNumber);
        }

        public async Task<Ticket?> GetByComplaintIdAsync(int complaintId)
        {
            return await _context.Tickets
                .FirstOrDefaultAsync(t => t.ComplaintId == complaintId);
        }

        public async Task<IEnumerable<Ticket>> GetTicketsByStatusAsync(
            string status)
        {
            return await _context.Tickets
                .Where(t => t.Status == status)
                .Include(t => t.Team)
                .Include(t => t.Assignments)
                    .ThenInclude(a => a.Technician)
                        .ThenInclude(t => t.User)
                .Include(t => t.Assignments)
                    .ThenInclude(a => a.AssignedByTeamHead)
                        .ThenInclude(th => th.User)
                .Include(t => t.TicketHistories)
                .Include(t => t.Complaint)
                    .ThenInclude(c => c.ComplaintSummary)
                .AsSplitQuery()
                .ToListAsync();
        }

        public async Task<IEnumerable<Ticket>> GetTeamTicketsAsync(int teamId)
        {
            return await _context.Tickets
                .Where(t => t.TeamId == teamId)
                .Include(t => t.Team)
                .Include(t => t.Assignments)
                    .ThenInclude(a => a.Technician)
                        .ThenInclude(t => t.User)
                .Include(t => t.Assignments)
                    .ThenInclude(a => a.AssignedByTeamHead)
                        .ThenInclude(th => th.User)
                .Include(t => t.TicketHistories)
                .Include(t => t.Complaint)
                    .ThenInclude(c => c.ComplaintSummary)
                .AsSplitQuery()
                .ToListAsync();
        }

        public async Task<IEnumerable<Ticket>> GetTechnicianTicketsAsync(
            int technicianId)
        {
            return await _context.Tickets
                .Where(t => t.Assignments.Any(a =>
                    a.TechnicianId == technicianId &&
                    a.UnassignedAt == null))
                .Include(t => t.Team)
                .Include(t => t.Assignments)
                    .ThenInclude(a => a.Technician)
                        .ThenInclude(t => t.User)
                .Include(t => t.Assignments)
                    .ThenInclude(a => a.AssignedByTeamHead)
                        .ThenInclude(th => th.User)
                .Include(t => t.TicketHistories)
                .Include(t => t.Complaint)
                    .ThenInclude(c => c.ComplaintSummary)
                .AsSplitQuery()
                .ToListAsync();
        }

        public async Task<IEnumerable<Ticket>> GetCustomerTicketsAsync(
            string customerUserId)
        {
            return await _context.Tickets
                .Where(t => t.Complaint.Customer.UserId == customerUserId)
                .Include(t => t.Team)
                .Include(t => t.Assignments)
                    .ThenInclude(a => a.Technician)
                        .ThenInclude(t => t.User)
                .Include(t => t.Assignments)
                    .ThenInclude(a => a.AssignedByTeamHead)
                        .ThenInclude(th => th.User)
                .Include(t => t.TicketHistories)
                .Include(t => t.Complaint)
                    .ThenInclude(c => c.ComplaintSummary)
                .AsSplitQuery()
                .ToListAsync();
        }
    }
}
