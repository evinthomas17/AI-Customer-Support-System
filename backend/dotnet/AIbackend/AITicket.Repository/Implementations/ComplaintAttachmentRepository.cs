
using AITicket.Data.Context;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AITicket.Repository.Implementations
{
    public class ComplaintAttachmentRepository
        : GenericRepository<ComplaintAttachment>,
          IComplaintAttachmentRepository
    {
        public ComplaintAttachmentRepository(
            ApplicationDbContext context)
            : base(context)
        {
        }

        public async Task<IEnumerable<ComplaintAttachment>>
            GetByComplaintIdAsync(int complaintId)
        {
            return await _context.ComplaintAttachments
                .Where(a => a.ComplaintId == complaintId)
                .OrderByDescending(a => a.UploadedAt)
                .ToListAsync();
        }

        public async Task<ComplaintAttachment?>
            GetByIdWithComplaintAsync(int attachmentId)
        {
            return await _context.ComplaintAttachments
                .Include(a => a.Complaint)
                .FirstOrDefaultAsync(
                    a => a.AttachmentId == attachmentId);
        }
    }
}
