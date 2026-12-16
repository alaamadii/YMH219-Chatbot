namespace Chatbot.Core;

/// <summary>Provider boundary. Implementations map provider failures into ChatResult.</summary>
public interface IChatService
{
    Task<ChatResult> SendAsync(
        IReadOnlyList<ChatMessage> messages,
        string model,
        CancellationToken cancellationToken);
}
