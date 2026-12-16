namespace Chatbot.Core;

/// <summary>An immutable, provider-independent message. Content is never included in diagnostic text.</summary>
public sealed record ChatMessage
{
    public ChatMessage(MessageRole role, string content)
    {
        if (!Enum.IsDefined(role))
            throw new ArgumentOutOfRangeException(nameof(role));
        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("A message must contain text.", nameof(content));

        Role = role;
        Content = content;
    }

    public MessageRole Role { get; }
    public string Content { get; }

    public override string ToString() => $"ChatMessage {{ Role = {Role}, Content = [redacted] }}";
}
