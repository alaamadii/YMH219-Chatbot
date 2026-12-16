using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Chatbot.Core;

namespace Chatbot.Infrastructure.Ollama;

/// <summary>Real asynchronous, non-streaming Ollama chat adapter.</summary>
public sealed class OllamaChatService : IChatService
{
    private readonly HttpClient _httpClient;
    private readonly OllamaOptions _options;

    // Production must use a shared client from OllamaHttpClientFactory.
    // Injection allows deterministic tests; the service never disposes the caller-owned client.
    public OllamaChatService(HttpClient httpClient, OllamaOptions? options = null)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _options = options ?? new OllamaOptions();
    }

    public async Task<ChatResult> SendAsync(
        IReadOnlyList<ChatMessage> messages, string model, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
            return ChatResult.Failure(ChatError.Cancelled);
        if (!MessageValidator.IsValidModel(model) || messages is null || messages.Count == 0 ||
            messages.Any(message => message is null) ||
            messages[^1].Role != MessageRole.User ||
            !MessageValidator.IsValidUserMessage(messages[^1].Content))
        {
            return ChatResult.Failure(ChatError.Validation);
        }

        // Snapshot the wire data before performing I/O; no conversation state is modified here.
        var payload = new OllamaChatRequestDto
        {
            Model = model.Trim(),
            Messages = messages.Select(message => new OllamaMessageDto
            {
                Role = message.Role switch
                {
                    MessageRole.System => "system",
                    MessageRole.User => "user",
                    MessageRole.Assistant => "assistant",
                    _ => throw new ArgumentOutOfRangeException(nameof(messages))
                },
                Content = message.Content
            }).ToArray(),
            Stream = false
        };

        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        deadline.CancelAfter(_options.RequestTimeout);
        var token = deadline.Token;

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, _options.ChatEndpoint)
            {
                Content = JsonContent.Create(payload)
            };

            using var response = await _httpClient.SendAsync(
                request, HttpCompletionOption.ResponseHeadersRead, token).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();

            if (!response.IsSuccessStatusCode)
            {
                var error = await ClassifyStatusAsync(response, token).ConfigureAwait(false);
                token.ThrowIfCancellationRequested();
                return ChatResult.Failure(error);
            }

            var body = await BoundedJsonBody.ReadAsync(response.Content, BoundedJsonBody.ChatLimit, token)
                .ConfigureAwait(false);
            var output = JsonSerializer.Deserialize<OllamaChatResponseDto>(body);
            token.ThrowIfCancellationRequested();

            var message = output?.Message;
            if (output?.Done != true || !string.IsNullOrWhiteSpace(output.Error) ||
                message?.Role != "assistant" || string.IsNullOrWhiteSpace(message.Content))
            {
                return ChatResult.Failure(ChatError.InvalidResponse);
            }

            return ChatResult.Success(new ChatMessage(MessageRole.Assistant, message.Content));
        }
        catch (Exception) when (cancellationToken.IsCancellationRequested)
        {
            return ChatResult.Failure(ChatError.Cancelled);
        }
        catch (Exception) when (deadline.IsCancellationRequested)
        {
            return ChatResult.Failure(ChatError.Timeout);
        }
        catch (OperationCanceledException)
        {
            return ChatResult.Failure(ChatError.Timeout);
        }
        catch (Exception error) when (error is JsonException or InvalidDataException)
        {
            return ChatResult.Failure(ChatError.InvalidResponse);
        }
        catch (HttpRequestException)
        {
            return ChatResult.Failure(ChatError.Unreachable);
        }
        catch (IOException)
        {
            return ChatResult.Failure(ChatError.Unreachable);
        }
        catch (Exception)
        {
            // Do not expose arbitrary response data or exceptions via the domain contract.
            return ChatResult.Failure(ChatError.Unexpected);
        }
    }

    private static async Task<ChatError> ClassifyStatusAsync(HttpResponseMessage response, CancellationToken token)
    {
        if ((int)response.StatusCode == 499)
            return ChatError.Cancelled;
        if (response.StatusCode is HttpStatusCode.RequestTimeout or HttpStatusCode.GatewayTimeout)
            return ChatError.Timeout;
        if (response.StatusCode != HttpStatusCode.NotFound)
            return ChatError.ProviderRejected;

        // 404 alone may also mean an incorrect endpoint. Inspect only for a model-not-found
        // indication and discard the provider's text instead of exposing it to the caller.
        try
        {
            var body = await BoundedJsonBody.ReadAsync(response.Content, BoundedJsonBody.ErrorLimit, token)
                .ConfigureAwait(false);
            var error = JsonSerializer.Deserialize<OllamaErrorDto>(body);
            var detail = error?.Error;
            if (!string.IsNullOrWhiteSpace(detail) &&
                detail.Contains("model", StringComparison.OrdinalIgnoreCase) &&
                (detail.Contains("not found", StringComparison.OrdinalIgnoreCase) ||
                 detail.Contains("does not exist", StringComparison.OrdinalIgnoreCase) ||
                 detail.Contains("no such model", StringComparison.OrdinalIgnoreCase)))
            {
                return ChatError.ModelNotFound;
            }
        }
        catch (Exception error) when (error is JsonException or InvalidDataException)
        {
            // A non-JSON or oversized 404 is not evidence of a missing model.
        }

        return ChatError.ProviderRejected;
    }
}
