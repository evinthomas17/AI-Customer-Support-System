namespace AITicket.Service.Interfaces;

public interface IDjangoChatService
{
    Task<string> SendMessageAsync(
        Guid conversationId,
        string content,
        CancellationToken cancellationToken = default
    );
}