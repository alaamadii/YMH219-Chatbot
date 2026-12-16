using System.Text.Json;
using Chatbot.Core;

namespace Chatbot.Infrastructure.Ollama;

/// <summary>Discovers model names reported by the same configured local server.</summary>
public sealed class OllamaModelCatalog : IModelCatalog
{
    private readonly HttpClient _client;
    private readonly Uri _endpoint;
    private readonly TimeSpan _timeout;

    public OllamaModelCatalog(HttpClient client, OllamaOptions options, TimeSpan? timeout = null)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
        ArgumentNullException.ThrowIfNull(options);
        _endpoint = new Uri(options.BaseUri, "api/tags");
        _timeout = timeout ?? TimeSpan.FromSeconds(10);
        if (_timeout <= TimeSpan.Zero || _timeout > TimeSpan.FromHours(1))
            throw new ArgumentOutOfRangeException(nameof(timeout));
    }

    public async Task<ModelCatalogResult> ListAsync(CancellationToken cancellationToken)
    {
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        deadline.CancelAfter(_timeout);
        var token = deadline.Token;

        try
        {
            token.ThrowIfCancellationRequested();
            using var response = await _client.GetAsync(_endpoint, HttpCompletionOption.ResponseHeadersRead, token)
                .ConfigureAwait(false);
            token.ThrowIfCancellationRequested();

            if (!response.IsSuccessStatusCode)
                return ModelCatalogResult.Failure(ChatError.ProviderRejected);

            var body = await BoundedJsonBody.ReadAsync(response.Content, BoundedJsonBody.CatalogLimit, token)
                .ConfigureAwait(false);
            using var json = JsonDocument.Parse(body);
            token.ThrowIfCancellationRequested();

            if (json.RootElement.ValueKind != JsonValueKind.Object ||
                !json.RootElement.TryGetProperty("models", out var entries) ||
                entries.ValueKind != JsonValueKind.Array)
                return ModelCatalogResult.Failure(ChatError.InvalidResponse);

            var tags = new List<string>();
            foreach (var entry in entries.EnumerateArray())
            {
                if (entry.ValueKind != JsonValueKind.Object)
                    return ModelCatalogResult.Failure(ChatError.InvalidResponse);

                if (!entry.TryGetProperty("name", out var name) || name.ValueKind != JsonValueKind.String)
                    return ModelCatalogResult.Failure(ChatError.InvalidResponse);

                var tag = name.GetString()!;
                // Skip explicit remote metadata and obvious cloud names. Server cloud disable remains required.
                if (HasRemoteValue(entry, "remote_host") || HasRemoteValue(entry, "remote_model") ||
                    !MessageValidator.IsValidModel(tag))
                    continue;

                tags.Add(tag);
            }
            return ModelCatalogResult.Success(tags);
        }
        catch (Exception) when (cancellationToken.IsCancellationRequested)
        {
            return ModelCatalogResult.Failure(ChatError.Cancelled);
        }
        catch (Exception) when (deadline.IsCancellationRequested)
        {
            return ModelCatalogResult.Failure(ChatError.Timeout);
        }
        catch (OperationCanceledException)
        {
            return ModelCatalogResult.Failure(ChatError.Timeout);
        }
        catch (Exception error) when (error is JsonException or InvalidDataException)
        {
            return ModelCatalogResult.Failure(ChatError.InvalidResponse);
        }
        catch (HttpRequestException)
        {
            return ModelCatalogResult.Failure(ChatError.Unreachable);
        }
        catch (IOException)
        {
            return ModelCatalogResult.Failure(ChatError.Unreachable);
        }
        catch (Exception)
        {
            return ModelCatalogResult.Failure(ChatError.Unexpected);
        }
    }

    private static bool HasRemoteValue(JsonElement entry, string property) =>
        entry.TryGetProperty(property, out var value) && value.ValueKind != JsonValueKind.Null &&
        (value.ValueKind != JsonValueKind.String || !string.IsNullOrWhiteSpace(value.GetString()));
}
