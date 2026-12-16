namespace Chatbot.Core;

/// <summary>Provider-neutral failure categories; no raw response bodies or exception text.</summary>
public enum ChatError
{
    Validation,
    Busy,
    Unreachable,
    Timeout,
    Cancelled,
    ModelNotFound,
    ProviderRejected,
    InvalidResponse,
    Unexpected
}
