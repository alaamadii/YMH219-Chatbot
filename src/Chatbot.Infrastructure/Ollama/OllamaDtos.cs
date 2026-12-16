using System.Text.Json.Serialization;

namespace Chatbot.Infrastructure.Ollama;

// Provider wire models, deliberately separate from Core records.
// No custom ToString: prompt and answer contents should not enter diagnostic output.
internal sealed class OllamaMessageDto
{
    public OllamaMessageDto() { }

    [JsonPropertyName("role")]
    public string? Role { get; init; }

    [JsonPropertyName("content")]
    public string? Content { get; init; }
}

internal sealed class OllamaChatRequestDto
{
    [JsonPropertyName("model")]
    public required string Model { get; init; }

    [JsonPropertyName("messages")]
    public required IReadOnlyList<OllamaMessageDto> Messages { get; init; }

    [JsonPropertyName("stream")]
    public bool Stream { get; init; }
}

internal sealed class OllamaChatResponseDto
{
    public OllamaChatResponseDto() { }

    [JsonPropertyName("message")]
    public OllamaMessageDto? Message { get; init; }

    [JsonPropertyName("done")]
    public bool? Done { get; init; }

    [JsonPropertyName("error")]
    public string? Error { get; init; }
}

internal sealed class OllamaErrorDto
{
    public OllamaErrorDto() { }

    [JsonPropertyName("error")]
    public string? Error { get; init; }
}
