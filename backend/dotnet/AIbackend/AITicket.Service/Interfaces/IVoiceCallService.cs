
using AITicket.Models.DTOs.VoiceCalls;

namespace AITicket.Service.Interfaces
{
    public interface IVoiceCallService
    {
        Task<VoiceCallResponseDto> CreateVoiceCallAsync(
            CreateVoiceCallDto dto,
            string requesterUserId,
            bool isAdmin);

        Task<VoiceCallResponseDto> UpdateVoiceCallAsync(
            int voiceCallId,
            UpdateVoiceCallDto dto,
            string requesterUserId,
            bool isAdmin);

        Task<VoiceCallResponseDto> GetByProviderCallIdAsync(
            string providerCallId,
            string requesterUserId,
            bool isAdmin);

        Task<IEnumerable<VoiceCallResponseDto>> GetComplaintVoiceCallsAsync(
            int complaintId,
            string requesterUserId,
            bool isAdmin);

        Task<VoiceCallResponseDto> GetVoiceCallWithMessagesAsync(
            int voiceCallId,
            string requesterUserId,
            bool isAdmin);
    }
}
