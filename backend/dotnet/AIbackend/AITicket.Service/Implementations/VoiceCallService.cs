
using AITicket.Models.DTOs.ConversationMessages;
using AITicket.Models.DTOs.VoiceCalls;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using AITicket.Service.Interfaces;

namespace AITicket.Service.Implementations
{
    public class VoiceCallService : IVoiceCallService
    {
        private readonly IVoiceCallRepository _voiceCallRepository;
        private readonly IComplaintRepository _complaintRepository;

        public VoiceCallService(
            IVoiceCallRepository voiceCallRepository,
            IComplaintRepository complaintRepository)
        {
            _voiceCallRepository = voiceCallRepository;
            _complaintRepository = complaintRepository;
        }

        // Create a new voice call record.
        public async Task<VoiceCallResponseDto> CreateVoiceCallAsync(
            CreateVoiceCallDto dto,
            string requesterUserId,
            bool isAdmin)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (dto.ComplaintId <= 0)
                throw new ArgumentException("Invalid complaint ID.");

            if (string.IsNullOrWhiteSpace(dto.CallProvider))
                throw new ArgumentException("Call provider is required.");

            if (string.IsNullOrWhiteSpace(dto.CallStatus))
                throw new ArgumentException("Call status is required.");

            var complaint = await _complaintRepository
                .GetComplaintWithDetailsAsync(dto.ComplaintId);

            if (complaint == null)
                throw new KeyNotFoundException("Complaint not found.");

            EnsureComplaintAccess(complaint, requesterUserId, isAdmin);

            if (!string.IsNullOrWhiteSpace(dto.ProviderCallId))
            {
                var existingCall = await _voiceCallRepository
                    .GetByProviderCallIdAsync(dto.ProviderCallId);

                if (existingCall != null)
                {
                    throw new InvalidOperationException(
                        "A voice call with this provider call ID already exists.");
                }
            }

            var voiceCall = new VoiceCall
            {
                ComplaintId = dto.ComplaintId,
                CallProvider = dto.CallProvider.Trim(),
                ProviderCallId = dto.ProviderCallId?.Trim(),
                CallStatus = dto.CallStatus.Trim(),
                StartedAt = DateTime.UtcNow
            };

            await _voiceCallRepository.AddAsync(voiceCall);
            await _voiceCallRepository.SaveChangesAsync();

            return MapToDto(voiceCall);
        }

        // Update voice call status, end time and recording URL.
        public async Task<VoiceCallResponseDto> UpdateVoiceCallAsync(
            int voiceCallId,
            UpdateVoiceCallDto dto,
            string requesterUserId,
            bool isAdmin)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (voiceCallId <= 0)
                throw new ArgumentException("Invalid voice call ID.");

            if (string.IsNullOrWhiteSpace(dto.CallStatus))
                throw new ArgumentException("Call status is required.");

            var voiceCall = await _voiceCallRepository
                .GetByIdAsync(voiceCallId);

            if (voiceCall == null)
                throw new KeyNotFoundException("Voice call not found.");

            await EnsureComplaintAccessAsync(
                voiceCall.ComplaintId, requesterUserId, isAdmin);

            if (dto.EndedAt.HasValue &&
                dto.EndedAt.Value < voiceCall.StartedAt)
            {
                throw new ArgumentException(
                    "End time cannot be earlier than start time.");
            }

            voiceCall.CallStatus = dto.CallStatus.Trim();
            voiceCall.EndedAt = dto.EndedAt;
            voiceCall.RecordingUrl = dto.RecordingUrl;

            _voiceCallRepository.Update(voiceCall);

            await _voiceCallRepository.SaveChangesAsync();

            return MapToDto(voiceCall);
        }

        // Retrieve a voice call using its provider call ID.
        public async Task<VoiceCallResponseDto> GetByProviderCallIdAsync(
            string providerCallId,
            string requesterUserId,
            bool isAdmin)
        {
            if (string.IsNullOrWhiteSpace(providerCallId))
                throw new ArgumentException("Provider call ID is required.");

            var voiceCall = await _voiceCallRepository
                .GetByProviderCallIdAsync(providerCallId);

            if (voiceCall == null)
                throw new KeyNotFoundException("Voice call not found.");

            await EnsureComplaintAccessAsync(
                voiceCall.ComplaintId, requesterUserId, isAdmin);

            return MapToDto(voiceCall);
        }

        // Retrieve all voice calls associated with a complaint.
        public async Task<IEnumerable<VoiceCallResponseDto>>
            GetComplaintVoiceCallsAsync(
                int complaintId,
                string requesterUserId,
                bool isAdmin)
        {
            if (complaintId <= 0)
                throw new ArgumentException("Invalid complaint ID.");

            var complaint = await _complaintRepository
                .GetComplaintWithDetailsAsync(complaintId);

            if (complaint == null)
                throw new KeyNotFoundException("Complaint not found.");

            EnsureComplaintAccess(complaint, requesterUserId, isAdmin);

            var voiceCalls = await _voiceCallRepository
                .GetComplaintVoiceCallsAsync(complaintId);

            return voiceCalls.Select(MapToDto);
        }

        // Retrieve a voice call together with its conversation messages.
        public async Task<VoiceCallResponseDto>
            GetVoiceCallWithMessagesAsync(
                int voiceCallId,
                string requesterUserId,
                bool isAdmin)
        {
            if (voiceCallId <= 0)
                throw new ArgumentException("Invalid voice call ID.");

            var voiceCall = await _voiceCallRepository
                .GetVoiceCallWithMessagesAsync(voiceCallId);

            if (voiceCall == null)
                throw new KeyNotFoundException("Voice call not found.");

            await EnsureComplaintAccessAsync(
                voiceCall.ComplaintId, requesterUserId, isAdmin);

            return MapToDto(voiceCall);
        }

        private async Task EnsureComplaintAccessAsync(
            int complaintId,
            string requesterUserId,
            bool isAdmin)
        {
            var complaint = await _complaintRepository
                .GetComplaintWithDetailsAsync(complaintId);

            if (complaint == null)
                throw new KeyNotFoundException("Complaint not found.");

            EnsureComplaintAccess(complaint, requesterUserId, isAdmin);
        }

        private static void EnsureComplaintAccess(
            Complaint complaint,
            string requesterUserId,
            bool isAdmin)
        {
            if (!isAdmin && complaint.Customer?.UserId != requesterUserId)
            {
                throw new UnauthorizedAccessException(
                    "You are not authorized to access voice calls for this complaint.");
            }
        }

        // Map VoiceCall entity to response DTO.
        private static VoiceCallResponseDto MapToDto(
            VoiceCall voiceCall)
        {
            return new VoiceCallResponseDto
            {
                VoiceCallId = voiceCall.VoiceCallId,
                ComplaintId = voiceCall.ComplaintId,
                CallProvider = voiceCall.CallProvider,
                ProviderCallId = voiceCall.ProviderCallId,
                CallStatus = voiceCall.CallStatus,
                StartedAt = voiceCall.StartedAt,
                EndedAt = voiceCall.EndedAt,
                RecordingUrl = voiceCall.RecordingUrl,

                ConversationMessages = voiceCall.ConversationMessages?
                    .Select(message => new ConversationMessageResponseDto
                    {
                        ConversationMessageId =
                            message.ConversationMessageId,

                        VoiceCallId = message.VoiceCallId,
                        Speaker = message.Speaker,
                        MessageText = message.MessageText,
                        Timestamp = message.Timestamp
                    })
                    .ToList() ?? new List<ConversationMessageResponseDto>()
            };
        }
    }
}
