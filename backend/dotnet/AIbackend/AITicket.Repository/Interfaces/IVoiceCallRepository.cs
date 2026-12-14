using AITicket.Models.Entities;

namespace AITicket.Repository.Interfaces
{
    public interface IVoiceCallRepository : IGenericRepository<VoiceCall>
    {
        Task<VoiceCall?> GetByProviderCallIdAsync(string providerCallId);

        Task<IEnumerable<VoiceCall>> GetComplaintVoiceCallsAsync(int complaintId);

        Task<VoiceCall?> GetVoiceCallWithMessagesAsync(int voiceCallId);
    }
}