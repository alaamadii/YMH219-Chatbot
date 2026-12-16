namespace Chatbot.Core;

/// <summary>An immutable snapshot of committed user/assistant pairs.</summary>
public sealed class Conversation
{
    private Conversation(Guid id, DateTimeOffset createdAtUtc, DateTimeOffset updatedAtUtc,
        IReadOnlyList<ChatMessage> messages)
    {
        Id = id;
        CreatedAtUtc = createdAtUtc;
        UpdatedAtUtc = updatedAtUtc;
        Messages = messages;
    }

    public Guid Id { get; }
    public DateTimeOffset CreatedAtUtc { get; }
    public DateTimeOffset UpdatedAtUtc { get; }
    public IReadOnlyList<ChatMessage> Messages { get; }

    internal static Conversation Empty()
    {
        var now = DateTimeOffset.UtcNow;
        return new Conversation(Guid.NewGuid(), now, now,
            Array.AsReadOnly(Array.Empty<ChatMessage>()));
    }

    internal static Conversation FromArchive(ConversationArchive archive)
    {
        var now = DateTimeOffset.UtcNow;
        return new Conversation(Guid.NewGuid(), now, now, archive.Messages);
    }

    internal Conversation AppendTurn(ChatMessage user, ChatMessage assistant)
    {
        if (user.Role != MessageRole.User || assistant.Role != MessageRole.Assistant)
            throw new ArgumentException("A committed turn must contain a user and an assistant message.");

        var messages = new List<ChatMessage>(Messages) { user, assistant };
        return new Conversation(Id, CreatedAtUtc, DateTimeOffset.UtcNow, messages.AsReadOnly());
    }
}
