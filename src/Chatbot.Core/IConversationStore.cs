namespace Chatbot.Core;

/// <summary>Explicit local archive operations; no implicit persistence.</summary>
public interface IConversationStore
{
    Task SaveAsync(ConversationArchive archive, CancellationToken cancellationToken);
    Task<ConversationArchive> LoadAsync(CancellationToken cancellationToken);
    Task DeleteAsync(CancellationToken cancellationToken);
}
