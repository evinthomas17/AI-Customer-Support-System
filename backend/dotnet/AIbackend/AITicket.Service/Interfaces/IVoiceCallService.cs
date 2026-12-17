
using AITicket.Models.DTOs.VoiceCalls;

namespace AITicket.Service.Interfaces
{
    public interface IVoiceCallService
    {
        Task<VoiceCallResponseDto> CreateVoiceCallAsync(
            CreateVoiceCallDto dto);

        Task<VoiceCallResponseDto> UpdateVoiceCallAsync(
            int voiceCallId,
            UpdateVoiceCallDto dto);

        Task<VoiceCallResponseDto> GetByProviderCallIdAsync(
            string providerCallId);

        Task<IEnumerable<VoiceCallResponseDto>> GetComplaintVoiceCallsAsync(
            int complaintId);

        Task<VoiceCallResponseDto> GetVoiceCallWithMessagesAsync(
            int voiceCallId);
    }
}
