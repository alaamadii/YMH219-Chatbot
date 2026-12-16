using Chatbot.Core;

namespace Chatbot.App.Presentation;

/// <summary>Actionable user-facing messages; never display provider exception or response text.</summary>
public static class ChatErrorText
{
    public static string For(ChatError error) => error switch
    {
        ChatError.Validation => "Enter a nonblank message within 16,000 characters and check the model.",
        ChatError.Busy => "A request is already in progress. Wait or cancel, then retry.",
        ChatError.Unreachable => "Cannot reach Ollama. Start the local server and try again.",
        ChatError.Timeout => "The reply timed out. Check Ollama or use a smaller local model, then retry.",
        ChatError.Cancelled => "Request cancelled. Your message is kept for retry.",
        ChatError.ModelNotFound => "Model not installed. Run ollama pull for the selected tag, or choose an installed model.",
        ChatError.ProviderRejected => "Ollama rejected the request. Check the model, endpoint or conversation size and retry.",
        ChatError.InvalidResponse => "Ollama returned an incomplete or invalid reply. Try again or check its version.",
        _ => "Could not complete the request. Check Ollama and try again."
    };
}
