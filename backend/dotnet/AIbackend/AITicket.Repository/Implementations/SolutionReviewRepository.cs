using AITicket.Data.Context;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AITicket.Repository.Implementations
{
    public class SolutionReviewRepository
        : GenericRepository<SolutionReview>, ISolutionReviewRepository
    {
        public SolutionReviewRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public async Task<IEnumerable<SolutionReview>> GetTicketReviewsAsync(int ticketId)
        {
            return await _dbSet
                .Where(r => r.TicketId == ticketId)
                .Include(r => r.ReviewedByTeamHead)
                    .ThenInclude(h => h.User)
                .OrderByDescending(r => r.SubmittedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<SolutionReview>> GetTeamHeadReviewsAsync(int teamHeadId)
        {
            return await _dbSet
                .Where(r => r.ReviewedByTeamHeadId == teamHeadId)
                .Include(r => r.Ticket)
                .OrderByDescending(r => r.SubmittedAt)
                .ToListAsync();
        }

        public async Task<SolutionReview?> GetLatestReviewAsync(int ticketId)
        {
            return await _dbSet
                .Where(r => r.TicketId == ticketId)
                .OrderByDescending(r => r.SubmittedAt)
                .FirstOrDefaultAsync();
        }
    }
}