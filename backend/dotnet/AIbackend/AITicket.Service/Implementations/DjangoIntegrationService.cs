
using System.Net.Http;
using System.Text;
using System.Text.Json;
using AITicket.Service.Interfaces;

namespace AITicket.Service.Implementations;

public class DjangoIntegrationService : IDjangoIntegrationService
{
    private readonly HttpClient _httpClient;

    public DjangoIntegrationService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> SendComplaintCreatedEventAsync(
        int complaintId,
        int customerId,
        CancellationToken cancellationToken = default)
    {
        var payload = JsonSerializer.Serialize(new
        {
            complaint_id = complaintId,
            customer_id = customerId
        });

        return await SendEventAsync(
            "complaint.created",
            $"complaint-{complaintId}",
            payload,
            cancellationToken
        );
    }

    public async Task<bool> SendEventAsync(
        string eventType,
        string externalEventId,
        string payload,
        CancellationToken cancellationToken = default)
    {
        using var payloadDocument = JsonDocument.Parse(payload);

        var request = new
        {
            event_type = eventType,
            external_event_id = externalEventId,
            payload = payloadDocument.RootElement
        };

        var json = JsonSerializer.Serialize(request);

        using var content = new StringContent(
            json,
            Encoding.UTF8,
            "application/json"
        );

        using var response = await _httpClient.PostAsync(
            "api/v1/integrations/complaints/",
            content,
            cancellationToken
        );

        var responseBody = await response.Content.ReadAsStringAsync(
            cancellationToken
        );

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Django Integration API failed. " +
                $"Status: {(int)response.StatusCode} " +
                $"{response.ReasonPhrase}. " +
                $"Response: {responseBody}"
            );
        }

        return true;
    }
}
