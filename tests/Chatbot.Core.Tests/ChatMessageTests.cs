using Xunit;

namespace Chatbot.Core.Tests;

public sealed class ChatMessageTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \t\n")]
    public void RejectsEmptyContent(string? content) =>
        Assert.Throws<ArgumentException>(() => new ChatMessage(MessageRole.User, content!));

    [Fact]
    public void RejectsUnknownRole() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ChatMessage((MessageRole)999, "text"));

    [Fact]
    public void PreservesUnicodeButRedactsDiagnosticText()
    {
        const string text = "  مرحباً — Türkçe —\nこんにちは  ";
        var message = new ChatMessage(MessageRole.User, text);

        Assert.Equal(text, message.Content);
        Assert.Equal(MessageRole.User, message.Role);
        Assert.DoesNotContain(text, message.ToString());
        Assert.Contains("[redacted]", message.ToString());
    }

    [Fact]
    public void ValidationAcceptsBoundaryAndRejectsTooLargeInput()
    {
        Assert.True(MessageValidator.IsValidUserMessage(new string('x', MessageValidator.MaxUserMessageLength)));
        Assert.False(MessageValidator.IsValidUserMessage(new string('x', MessageValidator.MaxUserMessageLength + 1)));
    }
}
