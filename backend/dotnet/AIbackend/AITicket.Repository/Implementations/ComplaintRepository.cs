using AITicket.Data.Context;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AITicket.Repository.Implementations
{
    public class ComplaintRepository : GenericRepository<Complaint>, IComplaintRepository
    {
        public ComplaintRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public async Task<Complaint?> GetComplaintWithDetailsAsync(int complaintId)
        {
            return await _dbSet
                .Include(c => c.Customer)
                    .ThenInclude(customer => customer.User)
                .Include(c => c.Product)
                .Include(c => c.Attachments)
                .Include(c => c.VoiceCalls)
                    .ThenInclude(call => call.ConversationMessages)
                .Include(c => c.ComplaintSummary)
                .FirstOrDefaultAsync(c => c.ComplaintId == complaintId);
        }

        public async Task<IEnumerable<Complaint>> GetCustomerComplaintsAsync(int customerId)
        {
            return await _dbSet
                .Where(c => c.CustomerId == customerId)
                .Include(c => c.Product)
                .OrderByDescending(c => c.ReportedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Complaint>> GetUnprocessedComplaintsAsync()
        {
            return await _dbSet
                .Where(c => !c.IsProcessed)
                .Include(c => c.Customer)
                    .ThenInclude(customer => customer.User)
                .Include(c => c.Product)
                .OrderBy(c => c.ReportedAt)
                .ToListAsync();
        }
    }
}