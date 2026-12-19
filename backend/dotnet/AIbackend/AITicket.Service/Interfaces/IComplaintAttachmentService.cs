
using AITicket.Models.DTOs.Complaint;

namespace AITicket.Service.Interfaces
{
    public interface IComplaintAttachmentService
    {
        Task<ComplaintAttachmentResponseDto> UploadAttachmentAsync(
            int complaintId,
            string userId,
            UploadComplaintAttachmentDto dto);

        Task<IEnumerable<ComplaintAttachmentResponseDto>>
            GetComplaintAttachmentsAsync(int complaintId, string userId);

        Task<(Stream Stream, string ContentType, string FileName)?>
            DownloadAttachmentAsync(int attachmentId, string userId);

        Task<bool> DeleteAttachmentAsync(
            int attachmentId,
            string userId);
    }
}
