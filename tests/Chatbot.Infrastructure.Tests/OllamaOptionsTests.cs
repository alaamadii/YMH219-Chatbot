using Chatbot.Infrastructure.Ollama;
using Xunit;

namespace Chatbot.Infrastructure.Tests;

public sealed class OllamaOptionsTests
{
    [Fact]
    public void DefaultConfigurationIsLocal()
    {
        var options = new OllamaOptions();
        Assert.Equal("http://localhost:11434/api/chat", options.ChatEndpoint.AbsoluteUri);
        Assert.Equal("qwen2.5:1.5b", OllamaOptions.DefaultModel);
        Assert.Equal(TimeSpan.FromMinutes(3), options.RequestTimeout);
    }

    [Theory]
    [InlineData("http://127.0.0.1:11435/")]
    [InlineData("http://[::1]:11434/")]
    [InlineData("https://localhost:11434/")]
    public void AcceptsLoopbackOrigins(string uri)
    {
        var options = new OllamaOptions(new Uri(uri));
        Assert.Equal("/api/chat", options.ChatEndpoint.AbsolutePath);
        Assert.True(options.ChatEndpoint.IsLoopback);
    }

    [Theory]
    [InlineData("https://example.com/")]
    [InlineData("http://192.168.1.10:11434/")]
    [InlineData("ftp://localhost/")]
    [InlineData("http://user:password@localhost:11434/")]
    [InlineData("http://localhost:11434/api/")]
    [InlineData("http://localhost:11434/?q=1")]
    [InlineData("http://localhost:11434/#fragment")]
    public void RejectsRemoteOrAmbiguousOrigins(string uri) =>
        Assert.Throws<ArgumentException>(() => new OllamaOptions(new Uri(uri)));

    [Fact]
    public void RejectsRelativeOrigin() =>
        Assert.Throws<ArgumentException>(() => new OllamaOptions(new Uri("api/chat", UriKind.Relative)));

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(3601)]
    public void RejectsInvalidTimeout(int seconds) =>
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new OllamaOptions(requestTimeout: TimeSpan.FromSeconds(seconds)));

    [Fact]
    public void ProductionClientUsesAdapterOwnedTimeout()
    {
        using var client = OllamaHttpClientFactory.Create();
        Assert.Equal(Timeout.InfiniteTimeSpan, client.Timeout);
    }
}
