
namespace AITicket.Service.Interfaces
{
    public interface IDjangoIntegrationService
    {
        Task<bool> SendComplaintCreatedEventAsync(
            int complaintId,
            int customerId,
            CancellationToken cancellationToken = default);

        Task<bool> SendEventAsync(
            string eventType,
            string externalEventId,
            string payload,
            CancellationToken cancellationToken = default);
    }
}
