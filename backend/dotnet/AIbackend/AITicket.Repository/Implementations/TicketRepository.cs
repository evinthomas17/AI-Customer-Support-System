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
            return await _dbSet
                .Include(t => t.Complaint)
                    .ThenInclude(c => c!.Product)
                .Include(t => t.Complaint)
                    .ThenInclude(c => c!.Customer)
                        .ThenInclude(customer => customer.User)
                .Include(t => t.Complaint)
                    .ThenInclude(c => c!.ComplaintSummary)
                .Include(t => t.Assignments)
                    .ThenInclude(a => a.Technician)
                        .ThenInclude(tech => tech.User)
                .Include(t => t.Assignments)
                    .ThenInclude(a => a.AssignedByTeamHead)
                        .ThenInclude(head => head.User)
                .Include(t => t.TicketHistories)
                .Include(t => t.SolutionReviews)
                    .ThenInclude(review => review.ReviewedByTeamHead)
                        .ThenInclude(head => head.User)
                .FirstOrDefaultAsync(t => t.TicketId == ticketId);
        }

        public async Task<Ticket?> GetByTicketNumberAsync(string ticketNumber)
        {
            return await _dbSet
                .FirstOrDefaultAsync(t => t.TicketNumber == ticketNumber);
        }

        public async Task<IEnumerable<Ticket>> GetTicketsByStatusAsync(string status)
        {
            return await _dbSet
                .Where(t => t.Status == status)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Ticket>> GetTeamTicketsAsync(int teamId)
        {
            return await _dbSet
                .Where(t => t.Assignments.Any(a =>
                    a.Technician.TeamId == teamId))
                .Include(t => t.Assignments)
                    .ThenInclude(a => a.Technician)
                        .ThenInclude(tech => tech.User)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Ticket>> GetTechnicianTicketsAsync(int technicianId)
        {
            return await _dbSet
                .Where(t => t.Assignments.Any(a =>
                    a.TechnicianId == technicianId &&
                    a.UnassignedAt == null))
                .Include(t => t.Complaint)
                    .ThenInclude(c => c!.Product)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }
    }
}