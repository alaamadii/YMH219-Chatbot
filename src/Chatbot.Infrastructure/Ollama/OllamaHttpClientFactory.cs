namespace Chatbot.Infrastructure.Ollama;

public static class OllamaHttpClientFactory
{
    /// <summary>
    /// Creates the production local transport. The application owns and reuses this client.
    /// Disable redirects and proxies so chat payloads are not silently forwarded.
    /// </summary>
    public static HttpClient Create() =>
        new(new HttpClientHandler
        {
            AllowAutoRedirect = false,
            UseProxy = false,
            UseCookies = false
        })
        {
            // OllamaChatService applies a per-request deadline including response-body reading.
            Timeout = Timeout.InfiniteTimeSpan
        };
}
