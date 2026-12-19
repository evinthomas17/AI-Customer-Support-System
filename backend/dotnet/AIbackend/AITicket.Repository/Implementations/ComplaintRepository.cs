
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

        // Get complaint with all related details.
        // Tracking is enabled because this method is also used for updating complaints.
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

        // Get all complaints belonging to a specific customer.
        // Attachments are included so the response contains attachment details.
        public async Task<IEnumerable<Complaint>> GetCustomerComplaintsAsync(int customerId)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(c => c.CustomerId == customerId)
                .Include(c => c.Product)
                .Include(c => c.Attachments)
                .OrderByDescending(c => c.ReportedAt)
                .ToListAsync();
        }

        // Get all complaints that have not yet been processed.
        public async Task<IEnumerable<Complaint>> GetUnprocessedComplaintsAsync()
        {
            return await _dbSet
                .AsNoTracking()
                .Where(c => !c.IsProcessed)
                .Include(c => c.Customer)
                    .ThenInclude(customer => customer.User)
                .Include(c => c.Product)
                .OrderBy(c => c.ReportedAt)
                .ToListAsync();
        }
    }
}
