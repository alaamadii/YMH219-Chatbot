namespace Chatbot.Core;

public static class MessageValidator
{
    // Application input guard, not a model token/context-window estimate.
    public const int MaxUserMessageLength = 16_000;

    public static bool IsValidUserMessage(string? content) =>
        !string.IsNullOrWhiteSpace(content) && content.Length <= MaxUserMessageLength;

    public static bool IsValidModel(string? model)
    {
        if (string.IsNullOrWhiteSpace(model))
            return false;

        var tag = model.Trim();
        // Reject obvious cloud-tag names, but a local server alias is not proof of local inference.
        return tag.Length <= 256 && !tag.Any(char.IsWhiteSpace) && !tag.Any(char.IsControl) &&
            !tag.EndsWith(":cloud", StringComparison.OrdinalIgnoreCase) &&
            !tag.EndsWith("-cloud", StringComparison.OrdinalIgnoreCase);
    }
}
