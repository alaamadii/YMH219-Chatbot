namespace Chatbot.Infrastructure.Ollama;

/// <summary>Bounds buffering even for chunked responses without a trustworthy Content-Length.</summary>
internal static class BoundedJsonBody
{
    internal const int ChatLimit = 4 * 1024 * 1024;
    internal const int CatalogLimit = 1024 * 1024;
    internal const int ErrorLimit = 64 * 1024;

    internal static async Task<byte[]> ReadAsync(HttpContent content, int maxBytes, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (content.Headers.ContentLength is long declared && declared > maxBytes)
            throw new InvalidDataException("Ollama response exceeds the configured size limit.");

        await using var stream = await content.ReadAsStreamAsync(token).ConfigureAwait(false);
        using var bytes = new MemoryStream();
        var buffer = new byte[8192];
        while (true)
        {
            // Request at most the remaining budget plus one byte to detect overflow.
            var count = (int)Math.Min(buffer.Length, maxBytes - bytes.Length + 1);
            var read = await stream.ReadAsync(buffer.AsMemory(0, count), token).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            if (read == 0)
                break;
            if (read > maxBytes - bytes.Length)
                throw new InvalidDataException("Ollama response exceeds the configured size limit.");
            bytes.Write(buffer, 0, read);
        }
        return bytes.ToArray();
    }
}
