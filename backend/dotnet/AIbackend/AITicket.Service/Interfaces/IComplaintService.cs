
using AITicket.Models.DTOs.Complaint;

namespace AITicket.Service.Interfaces
{
    public interface IComplaintService
    {
        Task<ComplaintResponseDto> CreateComplaintAsync(
            string userId,
            CreateComplaintDto dto);

        Task<ComplaintResponseDto?> GetComplaintByIdAsync(
            int complaintId,
            string userId);

        Task<IEnumerable<ComplaintResponseDto>> GetCustomerComplaintsAsync(
            string userId);

        Task<ComplaintResponseDto?> UpdateComplaintAsync(
            int complaintId,
            string userId,
            UpdateComplaintDto dto);

        Task<IEnumerable<ComplaintResponseDto>> GetUnprocessedComplaintsAsync();
    }
}
