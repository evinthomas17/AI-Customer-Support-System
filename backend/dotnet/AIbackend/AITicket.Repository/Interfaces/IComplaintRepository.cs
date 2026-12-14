using AITicket.Models.Entities;

namespace AITicket.Repository.Interfaces
{
    public interface IComplaintRepository : IGenericRepository<Complaint>
    {
        Task<Complaint?> GetComplaintWithDetailsAsync(int complaintId);

        Task<IEnumerable<Complaint>> GetCustomerComplaintsAsync(int customerId);

        Task<IEnumerable<Complaint>> GetUnprocessedComplaintsAsync();
    }
}