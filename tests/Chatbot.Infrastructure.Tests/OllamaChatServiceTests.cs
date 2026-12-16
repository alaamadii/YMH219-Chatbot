using System.Net;
using System.Text;
using System.Text.Json;
using Chatbot.Core;
using Chatbot.Infrastructure.Ollama;
using Xunit;

namespace Chatbot.Infrastructure.Tests;

public sealed class OllamaChatServiceTests
{
    private const string Model = "test-model";
    private static readonly TimeSpan TestTimeout = TimeSpan.FromSeconds(10);
    private static ChatMessage[] UserMessages => [new(MessageRole.User, "Explain C#")];

    [Fact]
    public async Task PostsOrderedRolesAndUnicodeWithStreamingDisabled()
    {
        var messages = new[]
        {
            new ChatMessage(MessageRole.System, "Study assistant"),
            new ChatMessage(MessageRole.User, "مرحبا"),
            new ChatMessage(MessageRole.Assistant, "Merhaba"),
            new ChatMessage(MessageRole.User, "Şimdi devam et")
        };
        string? sentBody = null;
        Uri? requestUri = null;
        HttpMethod? requestMethod = null;
        string? contentType = null;
        using var handler = new StubHandler(async (request, token) =>
        {
            sentBody = await request.Content!.ReadAsStringAsync(token);
            requestUri = request.RequestUri;
            requestMethod = request.Method;
            contentType = request.Content.Headers.ContentType?.MediaType;
            return JsonResponse("""{"message":{"role":"assistant","content":"Tamam — تمام"},"done":true}""");
        });
        using var client = CreateClient(handler);
        var service = new OllamaChatService(client);

        var result = await service.SendAsync(messages, " test-model ", CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(MessageRole.Assistant, result.AssistantMessage!.Role);
        Assert.Equal("Tamam — تمام", result.AssistantMessage.Content);
        Assert.Equal(HttpMethod.Post, requestMethod);
        Assert.Equal("http://localhost:11434/api/chat", requestUri!.AbsoluteUri);
        Assert.Equal("application/json", contentType);
        using var doc = JsonDocument.Parse(sentBody!);
        Assert.Equal(Model, doc.RootElement.GetProperty("model").GetString());
        Assert.False(doc.RootElement.GetProperty("stream").GetBoolean());
        var transmitted = doc.RootElement.GetProperty("messages").EnumerateArray().ToArray();
        Assert.Equal(new[] { "system", "user", "assistant", "user" },
            transmitted.Select(m => m.GetProperty("role").GetString()));
        Assert.Equal(messages.Select(m => m.Content),
            transmitted.Select(m => m.GetProperty("content").GetString()));
        Assert.Equal(1, handler.Calls);
    }

    [Fact]
    public async Task ConversationManagerSendsPreviousSuccessfulTurnOverHttp()
    {
        var payloads = new List<string>();
        using var handler = new StubHandler(async (request, token) =>
        {
            payloads.Add(await request.Content!.ReadAsStringAsync(token));
            return JsonResponse("""{"message":{"role":"assistant","content":"synthetic reply"},"done":true}""");
        });
        using var client = CreateClient(handler);
        var manager = new ConversationManager(new OllamaChatService(client));

        Assert.True((await manager.SendAsync("first", Model)).IsSuccess);
        Assert.True((await manager.SendAsync("follow up", Model)).IsSuccess);

        Assert.Equal(2, handler.Calls);
        using var second = JsonDocument.Parse(payloads[1]);
        var messages = second.RootElement.GetProperty("messages").EnumerateArray().ToArray();
        Assert.Equal(new[] { "user", "assistant", "user" },
            messages.Select(m => m.GetProperty("role").GetString()));
        Assert.Equal(new[] { "first", "synthetic reply", "follow up" },
            messages.Select(m => m.GetProperty("content").GetString()));
        Assert.Equal(4, manager.Current.Messages.Count);
    }

    [Fact]
    public async Task FailedHttpTurnDoesNotCommitAndRetryHasNoDuplicate()
    {
        var payloads = new List<string>();
        using var handler = new StubHandler(async (request, token) =>
        {
            payloads.Add(await request.Content!.ReadAsStringAsync(token));
            return payloads.Count == 1
                ? JsonResponse("""{"error":"unavailable"}""", HttpStatusCode.ServiceUnavailable)
                : JsonResponse("""{"message":{"role":"assistant","content":"synthetic retry"},"done":true}""");
        });
        using var client = CreateClient(handler);
        var manager = new ConversationManager(new OllamaChatService(client));

        var result = await manager.SendAsync("first", Model);
        Assert.Equal<ChatError?>(ChatError.ProviderRejected, result.Error);
        Assert.Empty(manager.Current.Messages);
        Assert.False(manager.IsBusy);
        Assert.True((await manager.SendAsync("first", Model)).IsSuccess);
        using var retry = JsonDocument.Parse(payloads[1]);
        Assert.Equal(1, retry.RootElement.GetProperty("messages").GetArrayLength());
        Assert.Equal(2, manager.Current.Messages.Count);
    }

    [Theory]
    [InlineData("not JSON")]
    [InlineData("null")]
    [InlineData("[]")]
    [InlineData("{}")]
    [InlineData("""{"done":true,"message":null}""")]
    [InlineData("""{"done":true,"message":{"role":"assistant"}}""")]
    [InlineData("""{"done":true,"message":{"role":"assistant","content":""}}""")]
    [InlineData("""{"done":true,"message":{"role":"assistant","content":"   "}}""")]
    [InlineData("""{"done":true,"message":{"role":"user","content":"not a reply"}}""")]
    [InlineData("""{"done":false,"message":{"role":"assistant","content":"partial"}}""")]
    [InlineData("""{"message":{"role":"assistant","content":"missing completion"}}""")]
    [InlineData("""{"done":true,"error":"failure","message":{"role":"assistant","content":"not accepted"}}""")]
    [InlineData("""{"done":"true","message":{"role":"assistant","content":"wrong type"}}""")]
    public async Task InvalidSuccessPayloadNeverProducesAssistantReply(string body)
    {
        using var handler = new StubHandler((_, _) => Task.FromResult(JsonResponse(body)));
        using var client = CreateClient(handler);
        var result = await new OllamaChatService(client).SendAsync(UserMessages, Model, CancellationToken.None);

        Assert.Equal<ChatError?>(ChatError.InvalidResponse, result.Error);
        Assert.Null(result.AssistantMessage);
    }

    [Theory]
    [InlineData(400, ChatError.ProviderRejected)]
    [InlineData(401, ChatError.ProviderRejected)]
    [InlineData(403, ChatError.ProviderRejected)]
    [InlineData(413, ChatError.ProviderRejected)]
    [InlineData(429, ChatError.ProviderRejected)]
    [InlineData(500, ChatError.ProviderRejected)]
    [InlineData(503, ChatError.ProviderRejected)]
    [InlineData(307, ChatError.ProviderRejected)]
    [InlineData(408, ChatError.Timeout)]
    [InlineData(504, ChatError.Timeout)]
    [InlineData(499, ChatError.Cancelled)]
    public async Task HttpStatusMapsToTypedFailureWithoutRetry(int status, ChatError expected)
    {
        using var handler = new StubHandler((_, _) => Task.FromResult(
            JsonResponse("""{"error":"synthetic private diagnostic"}""", (HttpStatusCode)status)));
        using var client = CreateClient(handler);
        var result = await new OllamaChatService(client).SendAsync(UserMessages, Model, CancellationToken.None);

        Assert.Equal<ChatError?>(expected, result.Error);
        Assert.Null(result.AssistantMessage);
        Assert.Equal(1, handler.Calls);
    }

    [Theory]
    [InlineData("""{"error":"model 'test-model' not found"}""", ChatError.ModelNotFound)]
    [InlineData("""{"error":"Model does not exist"}""", ChatError.ModelNotFound)]
    [InlineData("""{"error":"route not found"}""", ChatError.ProviderRejected)]
    [InlineData("404 page not found", ChatError.ProviderRejected)]
    [InlineData("{}", ChatError.ProviderRejected)]
    public async Task MissingModelIsDistinguishedFromUnknown404(string body, ChatError expected)
    {
        using var handler = new StubHandler((_, _) => Task.FromResult(JsonResponse(body, HttpStatusCode.NotFound)));
        using var client = CreateClient(handler);
        var result = await new OllamaChatService(client).SendAsync(UserMessages, Model, CancellationToken.None);

        Assert.Equal<ChatError?>(expected, result.Error);
        Assert.Null(result.AssistantMessage);
    }

    [Fact]
    public async Task NetworkExceptionMapsToUnreachable()
    {
        using var handler = new StubHandler((_, _) => throw new HttpRequestException("synthetic connection refused"));
        using var client = CreateClient(handler);
        var result = await new OllamaChatService(client).SendAsync(UserMessages, Model, CancellationToken.None);

        Assert.Equal<ChatError?>(ChatError.Unreachable, result.Error);
        Assert.Null(result.AssistantMessage);
    }

    [Fact]
    public async Task UnexpectedExceptionIsSanitized()
    {
        using var handler = new StubHandler((_, _) => throw new InvalidOperationException("private diagnostic"));
        using var client = CreateClient(handler);
        var result = await new OllamaChatService(client).SendAsync(UserMessages, Model, CancellationToken.None);

        Assert.Equal<ChatError?>(ChatError.Unexpected, result.Error);
        Assert.Null(result.AssistantMessage);
    }

    [Fact]
    public async Task InvalidInputDoesNotSendHttpRequest()
    {
        using var handler = new StubHandler((_, _) => throw new InvalidOperationException("must not be called"));
        using var client = CreateClient(handler);
        var service = new OllamaChatService(client);

        Assert.Equal<ChatError?>(ChatError.Validation, (await service.SendAsync(UserMessages, " ", CancellationToken.None)).Error);
        Assert.Equal<ChatError?>(ChatError.Validation, (await service.SendAsync([], Model, CancellationToken.None)).Error);
        Assert.Equal<ChatError?>(ChatError.Validation, (await service.SendAsync(
            [new ChatMessage(MessageRole.Assistant, "not user")], Model, CancellationToken.None)).Error);
        Assert.Equal<ChatError?>(ChatError.Validation, (await service.SendAsync(
            [new ChatMessage(MessageRole.User, new string('x', MessageValidator.MaxUserMessageLength + 1))],
            Model, CancellationToken.None)).Error);
        Assert.Equal(0, handler.Calls);
    }

    [Fact]
    public async Task PreCancelledRequestDoesNotSendHttpRequest()
    {
        using var handler = new StubHandler((_, _) => throw new InvalidOperationException("must not be called"));
        using var client = CreateClient(handler);
        using var source = new CancellationTokenSource();
        source.Cancel();
        var result = await new OllamaChatService(client).SendAsync(UserMessages, Model, source.Token);

        Assert.Equal<ChatError?>(ChatError.Cancelled, result.Error);
        Assert.Equal(0, handler.Calls);
    }

    [Fact]
    public async Task CallerCancellationInterruptsTransport()
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var handler = new StubHandler(async (_, token) =>
        {
            started.TrySetResult();
            await Task.Delay(Timeout.InfiniteTimeSpan, token);
            return JsonResponse("{}");
        });
        using var client = CreateClient(handler);
        using var source = new CancellationTokenSource();
        var send = new OllamaChatService(client).SendAsync(UserMessages, Model, source.Token);
        await started.Task.WaitAsync(TestTimeout);
        source.Cancel();

        Assert.Equal<ChatError?>(ChatError.Cancelled, (await send.WaitAsync(TestTimeout)).Error);
    }

    [Fact]
    public async Task ServiceDeadlineMapsToTimeoutRatherThanCallerCancellation()
    {
        using var handler = new StubHandler(async (_, token) =>
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, token);
            return JsonResponse("{}");
        });
        using var client = CreateClient(handler);
        var service = new OllamaChatService(client, new OllamaOptions(requestTimeout: TimeSpan.FromMilliseconds(250)));

        var result = await service.SendAsync(UserMessages, Model, CancellationToken.None).WaitAsync(TestTimeout);
        Assert.Equal<ChatError?>(ChatError.Timeout, result.Error);
    }

    [Fact]
    public async Task ServiceDeadlineAlsoCoversResponseBody()
    {
        using var handler = new StubHandler((_, _) => Task.FromResult(
            new HttpResponseMessage(HttpStatusCode.OK) { Content = new StreamContent(new WaitingStream()) }));
        using var client = CreateClient(handler);
        var service = new OllamaChatService(client, new OllamaOptions(requestTimeout: TimeSpan.FromMilliseconds(250)));

        var result = await service.SendAsync(UserMessages, Model, CancellationToken.None).WaitAsync(TestTimeout);
        Assert.Equal<ChatError?>(ChatError.Timeout, result.Error);
    }

    private static HttpClient CreateClient(HttpMessageHandler handler) =>
        new(handler, disposeHandler: false) { Timeout = Timeout.InfiniteTimeSpan };

    private static HttpResponseMessage JsonResponse(string body, HttpStatusCode status = HttpStatusCode.OK) =>
        new(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

    private sealed class StubHandler(
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send) : HttpMessageHandler
    {
        public int Calls { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;
            return send(request, cancellationToken);
        }
    }

    private sealed class WaitingStream : Stream
    {
        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public override void Flush() => throw new NotSupportedException();
        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

        public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
            return 0;
        }

        public override async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
            return 0;
        }
    }
}
