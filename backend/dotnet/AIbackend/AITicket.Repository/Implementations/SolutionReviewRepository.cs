
using AITicket.Data.Context;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AITicket.Repository.Implementations
{
    public class SolutionReviewRepository
        : GenericRepository<SolutionReview>,
          ISolutionReviewRepository
    {
        public SolutionReviewRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public async Task<IEnumerable<SolutionReview>>
            GetTicketReviewsAsync(int ticketId)
        {
            return await _context.SolutionReviews
                .Where(sr => sr.TicketId == ticketId)
                .Include(sr => sr.Technician)
                    .ThenInclude(t => t.User)
                .Include(sr => sr.ReviewedByTeamHead)
                    .ThenInclude(th => th.User)
                .OrderByDescending(sr => sr.SubmittedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<SolutionReview>>
            GetTeamHeadReviewsAsync(int teamHeadId)
        {
            return await _context.SolutionReviews
                .Where(sr => sr.ReviewedByTeamHeadId == teamHeadId)
                .Include(sr => sr.Technician)
                    .ThenInclude(t => t.User)
                .Include(sr => sr.Ticket)
                .OrderByDescending(sr => sr.SubmittedAt)
                .ToListAsync();
        }

        public async Task<SolutionReview?> GetLatestReviewAsync(
            int ticketId)
        {
            return await _context.SolutionReviews
                .Where(sr => sr.TicketId == ticketId)
                .Include(sr => sr.Technician)
                    .ThenInclude(t => t.User)
                .Include(sr => sr.ReviewedByTeamHead)
                    .ThenInclude(th => th.User)
                .OrderByDescending(sr => sr.SubmittedAt)
                .FirstOrDefaultAsync();
        }
    }
}
