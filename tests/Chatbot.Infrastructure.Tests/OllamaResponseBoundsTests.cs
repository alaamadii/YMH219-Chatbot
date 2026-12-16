using System.Net;
using System.Text;
using Chatbot.Core;
using Chatbot.Infrastructure.Ollama;
using Xunit;

namespace Chatbot.Infrastructure.Tests;

public sealed class OllamaResponseBoundsTests
{
    private const int ChatLimit = 4 * 1024 * 1024;
    private const int CatalogLimit = 1024 * 1024;
    private const int ErrorLimit = 64 * 1024;
    private const string ValidReply = """{"done":true,"message":{"role":"assistant","content":"ok"}}""";

    [Fact]
    public async Task DeclaredOversizedChatIsRejectedWithoutReadingBody()
    {
        using var stream = new PaddedStream(ValidReply, ChatLimit + 1);
        using var content = new StreamContent(stream);
        content.Headers.ContentLength = ChatLimit + 1;
        using var client = Client(content);
        var result = await Send(client);
        Assert.Equal<ChatError?>(ChatError.InvalidResponse, result.Error);
        Assert.Equal(0, stream.BytesRead);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ActualOversizedChatIsRejectedWithAbsentOrFalseLength(bool misleadingHeader)
    {
        using var stream = new PaddedStream(ValidReply, ChatLimit + 4096);
        using var content = new StreamContent(stream);
        if (misleadingHeader)
            content.Headers.ContentLength = 100;
        else
            Assert.Null(content.Headers.ContentLength);

        using var client = Client(content);
        var result = await Send(client);
        Assert.Equal<ChatError?>(ChatError.InvalidResponse, result.Error);
        Assert.Null(result.AssistantMessage);
        Assert.Equal(ChatLimit + 1, stream.BytesRead);
    }

    [Fact]
    public async Task ExactChatLimitWithValidJsonSucceeds()
    {
        using var stream = new PaddedStream(ValidReply, ChatLimit);
        using var client = Client(new StreamContent(stream));
        var result = await Send(client);
        Assert.True(result.IsSuccess);
        Assert.Equal("ok", result.AssistantMessage!.Content);
        Assert.Equal(ChatLimit, stream.BytesRead);
    }

    [Fact]
    public async Task OversizedCatalogDoesNotReturnPartialList()
    {
        using var stream = new PaddedStream("""{"models":[{"name":"qwen2.5:1.5b"}]}""", CatalogLimit + 1024);
        using var client = Client(new StreamContent(stream));
        var result = await new OllamaModelCatalog(client, new OllamaOptions()).ListAsync(CancellationToken.None);
        Assert.Equal<ChatError?>(ChatError.InvalidResponse, result.Error);
        Assert.Empty(result.Models);
        Assert.Equal(CatalogLimit + 1, stream.BytesRead);
    }

    [Fact]
    public async Task OversizedNotFoundDoesNotTrustPartialProviderError()
    {
        using var stream = new PaddedStream("""{"error":"model not found"}""", ErrorLimit + 1024);
        using var client = Client(new StreamContent(stream), HttpStatusCode.NotFound);
        var result = await Send(client);
        Assert.Equal<ChatError?>(ChatError.ProviderRejected, result.Error);
        Assert.Equal(ErrorLimit + 1, stream.BytesRead);
    }

    private static Task<ChatResult> Send(HttpClient client) =>
        new OllamaChatService(client).SendAsync([new ChatMessage(MessageRole.User, "Hello")],
            OllamaOptions.DefaultModel, CancellationToken.None);

    private static HttpClient Client(HttpContent content, HttpStatusCode status = HttpStatusCode.OK) =>
        new(new StubHandler(content, status));

    private sealed class StubHandler(HttpContent content, HttpStatusCode status) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(status) { Content = content });
    }

    // Emits a valid JSON prefix followed by whitespace, without allocating the large source body.
    private sealed class PaddedStream(string json, int length) : Stream
    {
        private readonly byte[] _prefix = Encoding.UTF8.GetBytes(json);
        public int BytesRead { get; private set; }
        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public override void Flush() => throw new NotSupportedException();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override int Read(byte[] buffer, int offset, int count) => Fill(buffer.AsSpan(offset, count));
        public override int Read(Span<byte> buffer) => Fill(buffer);
        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return ValueTask.FromResult(Fill(buffer.Span));
        }

        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(Fill(buffer.AsSpan(offset, count)));
        }

        private int Fill(Span<byte> buffer)
        {
            var count = Math.Min(buffer.Length, length - BytesRead);
            var destination = buffer[..count];
            destination.Fill((byte)' ');
            if (BytesRead < _prefix.Length)
            {
                var prefixCount = Math.Min(count, _prefix.Length - BytesRead);
                _prefix.AsSpan(BytesRead, prefixCount).CopyTo(destination);
            }

            BytesRead += count;
            return count;
        }
    }
}
