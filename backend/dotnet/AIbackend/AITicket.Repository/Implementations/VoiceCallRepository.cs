using AITicket.Data.Context;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AITicket.Repository.Implementations
{
    public class VoiceCallRepository
        : GenericRepository<VoiceCall>, IVoiceCallRepository
    {
        public VoiceCallRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public async Task<VoiceCall?> GetByProviderCallIdAsync(string providerCallId)
        {
            return await _dbSet
                .FirstOrDefaultAsync(v => v.ProviderCallId == providerCallId);
        }

        public async Task<IEnumerable<VoiceCall>> GetComplaintVoiceCallsAsync(int complaintId)
        {
            return await _dbSet
                .Where(v => v.ComplaintId == complaintId)
                .OrderByDescending(v => v.StartedAt)
                .ToListAsync();
        }

        public async Task<VoiceCall?> GetVoiceCallWithMessagesAsync(int voiceCallId)
        {
            return await _dbSet
                .Include(v => v.ConversationMessages)
                .FirstOrDefaultAsync(v => v.VoiceCallId == voiceCallId);
        }
    }
}