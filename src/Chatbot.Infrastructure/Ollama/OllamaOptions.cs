namespace Chatbot.Infrastructure.Ollama;

/// <summary>Immutable configuration for the local-only Ollama adapter.</summary>
public sealed class OllamaOptions
{
    public const string DefaultModel = "qwen2.5:1.5b";
    public static readonly Uri DefaultBaseUri = new("http://localhost:11434/");
    public static readonly TimeSpan DefaultRequestTimeout = TimeSpan.FromMinutes(3);

    public OllamaOptions(Uri? baseUri = null, TimeSpan? requestTimeout = null)
    {
        BaseUri = baseUri ?? DefaultBaseUri;
        RequestTimeout = requestTimeout ?? DefaultRequestTimeout;

        if (!BaseUri.IsAbsoluteUri ||
            (BaseUri.Scheme != Uri.UriSchemeHttp && BaseUri.Scheme != Uri.UriSchemeHttps) ||
            !BaseUri.IsLoopback ||
            BaseUri.AbsolutePath != "/" ||
            BaseUri.UserInfo.Length != 0 ||
            BaseUri.Query.Length != 0 ||
            BaseUri.Fragment.Length != 0)
        {
            throw new ArgumentException("Use an HTTP(S) loopback origin without a path, credentials, query or fragment.",
                nameof(baseUri));
        }

        if (RequestTimeout <= TimeSpan.Zero || RequestTimeout > TimeSpan.FromHours(1))
            throw new ArgumentOutOfRangeException(nameof(requestTimeout), "Timeout must be positive and at most one hour.");

        ChatEndpoint = new Uri(BaseUri, "api/chat");
    }

    public Uri BaseUri { get; }
    public Uri ChatEndpoint { get; }
    public TimeSpan RequestTimeout { get; }
}
