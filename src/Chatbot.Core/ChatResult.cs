namespace Chatbot.Core;

/// <summary>Either one valid assistant message or one typed failure, never both.</summary>
public sealed class ChatResult
{
    private ChatResult(ChatMessage? assistantMessage, ChatError? error)
    {
        AssistantMessage = assistantMessage;
        Error = error;
    }

    public bool IsSuccess => AssistantMessage is not null;
    public ChatMessage? AssistantMessage { get; }
    public ChatError? Error { get; }

    public static ChatResult Success(ChatMessage assistantMessage)
    {
        ArgumentNullException.ThrowIfNull(assistantMessage);
        if (assistantMessage.Role != MessageRole.Assistant)
            throw new ArgumentException("A successful result requires an assistant message.", nameof(assistantMessage));

        return new ChatResult(assistantMessage, null);
    }

    public static ChatResult Failure(ChatError error)
    {
        if (!Enum.IsDefined(error))
            throw new ArgumentOutOfRangeException(nameof(error));

        return new ChatResult(null, error);
    }
}
