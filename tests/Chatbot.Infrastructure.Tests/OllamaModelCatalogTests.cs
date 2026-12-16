using System.Net;
using System.Text;
using Chatbot.Core;
using Chatbot.Infrastructure.Ollama;
using Xunit;

namespace Chatbot.Infrastructure.Tests;

public sealed class OllamaModelCatalogTests
{
    [Fact]
    public async Task GetsActualTagsAndFiltersObviousRemoteEntries()
    {
        Uri? endpoint = null;
        HttpMethod? method = null;
        using var client = new HttpClient(new StubHandler((request, _) =>
        {
            endpoint = request.RequestUri;
            method = request.Method;
            return Task.FromResult(Json("""
                {"models":[{"name":"qwen2.5:1.5b"},{"name":"gemma:2b"},{"name":"gemma:2b"},
                {"name":"model:cloud"},{"name":"model:large-cloud"},{"name":"alias","remote_host":"https://example.test"}]}
                """));
        }));
        var result = await new OllamaModelCatalog(client, new OllamaOptions()).ListAsync(CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(HttpMethod.Get, method);
        Assert.Equal("http://localhost:11434/api/tags", endpoint!.AbsoluteUri);
        Assert.Equal(new[] { "gemma:2b", "qwen2.5:1.5b" }, result.Models);
    }

    [Fact]
    public async Task EmptyCatalogDoesNotInventModels()
    {
        using var client = new HttpClient(new StubHandler((_, _) => Task.FromResult(Json("""{"models":[]}"""))));
        var result = await new OllamaModelCatalog(client, new OllamaOptions()).ListAsync(CancellationToken.None);
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Models);
    }

    [Theory]
    [InlineData("not JSON")]
    [InlineData("{}")]
    [InlineData("""{"models":null}""")]
    [InlineData("""{"models":[{}]}""")]
    public async Task InvalidCatalogReturnsTypedFailure(string body)
    {
        using var client = new HttpClient(new StubHandler((_, _) => Task.FromResult(Json(body))));
        var result = await new OllamaModelCatalog(client, new OllamaOptions()).ListAsync(CancellationToken.None);
        Assert.Equal<ChatError?>(ChatError.InvalidResponse, result.Error);
        Assert.Empty(result.Models);
    }

    [Fact]
    public async Task NetworkFailureDoesNotReturnInventedModel()
    {
        using var client = new HttpClient(new StubHandler((_, _) => throw new HttpRequestException("synthetic")));
        var result = await new OllamaModelCatalog(client, new OllamaOptions()).ListAsync(CancellationToken.None);
        Assert.Equal<ChatError?>(ChatError.Unreachable, result.Error);
        Assert.Empty(result.Models);
    }

    [Fact]
    public async Task AlreadyCancelledCatalogDoesNotContactServer()
    {
        using var client = new HttpClient(new StubHandler((_, _) => throw new InvalidOperationException("must not be called")));
        using var source = new CancellationTokenSource();
        source.Cancel();
        var result = await new OllamaModelCatalog(client, new OllamaOptions()).ListAsync(source.Token);
        Assert.Equal<ChatError?>(ChatError.Cancelled, result.Error);
    }

    private static HttpResponseMessage Json(string text) =>
        new(HttpStatusCode.OK) { Content = new StringContent(text, Encoding.UTF8, "application/json") };

    private sealed class StubHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            send(request, cancellationToken);
    }
}
