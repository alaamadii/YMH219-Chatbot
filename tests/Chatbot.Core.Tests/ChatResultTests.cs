using Xunit;

namespace Chatbot.Core.Tests;

public sealed class ChatResultTests
{
    [Fact]
    public void SuccessContainsAssistantOnly()
    {
        var assistant = new ChatMessage(MessageRole.Assistant, "Synthetic reply");
        var result = ChatResult.Success(assistant);

        Assert.True(result.IsSuccess);
        Assert.Same(assistant, result.AssistantMessage);
        Assert.Null(result.Error);
    }

    [Theory]
    [InlineData(MessageRole.User)]
    [InlineData(MessageRole.System)]
    public void SuccessRejectsOtherRoles(MessageRole role) =>
        Assert.Throws<ArgumentException>(() => ChatResult.Success(new ChatMessage(role, "not an answer")));

    [Fact]
    public void FailureNeverContainsAnAssistantMessage()
    {
        var result = ChatResult.Failure(ChatError.Unreachable);

        Assert.False(result.IsSuccess);
        Assert.Null(result.AssistantMessage);
        Assert.Equal<ChatError?>(ChatError.Unreachable, result.Error);
    }

    [Fact]
    public void FailureRejectsUnknownCategory() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => ChatResult.Failure((ChatError)999));
}
