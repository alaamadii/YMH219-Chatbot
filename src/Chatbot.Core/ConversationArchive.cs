namespace Chatbot.Core;

/// <summary>Validated, immutable archive of committed turns and their conversation settings.</summary>
public sealed class ConversationArchive
{
    public const int MaxSystemPromptLength = 4_000;

    public ConversationArchive(string model, string? systemPrompt, IEnumerable<ChatMessage> messages)
    {
        if (!MessageValidator.IsValidModel(model))
            throw new ArgumentException("A supported local model tag is required.", nameof(model));
        if (systemPrompt is not null && systemPrompt.Length > MaxSystemPromptLength)
            throw new ArgumentException("System prompt is too long.", nameof(systemPrompt));
        ArgumentNullException.ThrowIfNull(messages);

        var snapshot = messages.ToArray();
        if (snapshot.Length % 2 != 0)
            throw new ArgumentException("Archive must contain complete message pairs.", nameof(messages));
        for (var i = 0; i < snapshot.Length; i++)
        {
            var message = snapshot[i];
            if (message is null || message.Role != (i % 2 == 0 ? MessageRole.User : MessageRole.Assistant) ||
                (message.Role == MessageRole.User && !MessageValidator.IsValidUserMessage(message.Content)))
                throw new ArgumentException("Archive contains an invalid message sequence.", nameof(messages));
        }

        Model = model.Trim();
        SystemPrompt = string.IsNullOrWhiteSpace(systemPrompt) ? null : systemPrompt;
        Messages = Array.AsReadOnly(snapshot);
    }

    public string Model { get; }
    public string? SystemPrompt { get; }
    public IReadOnlyList<ChatMessage> Messages { get; }
}
