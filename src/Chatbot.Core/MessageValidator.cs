namespace Chatbot.Core;

public static class MessageValidator
{
    // Application input guard, not a model token/context-window estimate.
    public const int MaxUserMessageLength = 16_000;

    public static bool IsValidUserMessage(string? content) =>
        !string.IsNullOrWhiteSpace(content) && content.Length <= MaxUserMessageLength;

    public static bool IsValidModel(string? model) => !string.IsNullOrWhiteSpace(model);
}
