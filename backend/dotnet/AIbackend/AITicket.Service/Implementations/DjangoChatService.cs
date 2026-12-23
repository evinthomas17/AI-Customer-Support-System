
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Text.Json;
using AITicket.Service.Interfaces;

namespace AITicket.Service.Implementations;

public class DjangoChatService : IDjangoChatService
{
    private readonly HttpClient _httpClient;

    public DjangoChatService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> SendMessageAsync(
        Guid conversationId,
        string content,
        CancellationToken cancellationToken = default)
    {
        var request = new
        {
            conversation_id = conversationId,
            content = content
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "api/v1/conversations/chat/",
            request,
            cancellationToken
        );

        var responseBody = await response.Content.ReadAsStringAsync(
            cancellationToken
        );

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Django Chat API failed with status {(int)response.StatusCode}: {responseBody}"
            );
        }

        using var document = JsonDocument.Parse(responseBody);

        var root = document.RootElement;

        if (!root.TryGetProperty("success", out var success) ||
            !success.GetBoolean())
        {
            throw new InvalidOperationException(
                "Django Chat API did not return a successful response."
            );
        }

        return root
            .GetProperty("ai_response")
            .GetProperty("response")
            .GetString()
            ?? throw new InvalidOperationException(
                "Django returned an empty AI response."
            );
    }
}
