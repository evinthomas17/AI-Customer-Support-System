
using AITicket.Models.Entities;

namespace AITicket.Repository.Interfaces
{
    public interface IComplaintAttachmentRepository
        : IGenericRepository<ComplaintAttachment>
    {
        Task<IEnumerable<ComplaintAttachment>> GetByComplaintIdAsync(
            int complaintId);

        Task<ComplaintAttachment?> GetByIdWithComplaintAsync(
            int attachmentId);
    }
}
