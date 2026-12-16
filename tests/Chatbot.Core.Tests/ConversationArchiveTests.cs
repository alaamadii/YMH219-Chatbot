using Xunit;

namespace Chatbot.Core.Tests;

public sealed class ConversationArchiveTests
{
    [Fact]
    public void ArchiveCopiesCommittedPairsAndNormalizesSettings()
    {
        var source = new[] { new ChatMessage(MessageRole.User, "مرحبا"), new ChatMessage(MessageRole.Assistant, "Türkçe") };
        var archive = new ConversationArchive(" test-model ", " ", source);
        source[0] = new ChatMessage(MessageRole.User, "changed");

        Assert.Equal("test-model", archive.Model);
        Assert.Null(archive.SystemPrompt);
        Assert.Equal("مرحبا", archive.Messages[0].Content);
        Assert.Throws<NotSupportedException>(() => ((IList<ChatMessage>)archive.Messages).Clear());
    }

    [Fact]
    public void ArchiveRejectsIncompleteOrWrongRolePairs()
    {
        var user = new ChatMessage(MessageRole.User, "user");
        var assistant = new ChatMessage(MessageRole.Assistant, "assistant");

        Assert.Throws<ArgumentException>(() => new ConversationArchive("test", null, [user]));
        Assert.Throws<ArgumentException>(() => new ConversationArchive("test", null, [assistant, user]));
        Assert.Throws<ArgumentException>(() => new ConversationArchive("test", null,
            [new ChatMessage(MessageRole.System, "system"), assistant]));
    }

    [Theory]
    [InlineData("")]
    [InlineData("invalid tag")]
    [InlineData("model:cloud")]
    [InlineData("model:1b-cloud")]
    public void ArchiveRejectsUnsupportedModelNames(string model) =>
        Assert.Throws<ArgumentException>(() => new ConversationArchive(model, null, []));

    [Fact]
    public void RejectsOversizeSystemPrompt() =>
        Assert.Throws<ArgumentException>(() => new ConversationArchive("test",
            new string('x', ConversationArchive.MaxSystemPromptLength + 1), []));

    [Fact]
    public async Task RestoredPromptAndHistoryAppearOnceInNextRequest()
    {
        var provider = new RecordingService();
        var manager = new ConversationManager(provider, "old");
        manager.Restore(new ConversationArchive("test", "study role",
            [new ChatMessage(MessageRole.User, "first"), new ChatMessage(MessageRole.Assistant, "reply")]));

        Assert.Equal("study role", manager.SystemPrompt);
        Assert.True((await manager.SendAsync("follow up", "test")).IsSuccess);
        Assert.Equal(new[] { MessageRole.System, MessageRole.User, MessageRole.Assistant, MessageRole.User },
            provider.Messages.Select(message => message.Role));
        Assert.Equal(new[] { "study role", "first", "reply", "follow up" },
            provider.Messages.Select(message => message.Content));
        var archive = manager.CreateArchive("test");
        Assert.Equal(4, archive.Messages.Count);
        Assert.Equal("study role", archive.SystemPrompt);
    }

    [Fact]
    public async Task RestoreAndSaveAreRejectedWhileManagerHasPendingRequest()
    {
        var pending = new TaskCompletionSource<ChatResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        var manager = new ConversationManager(new RecordingService(pending.Task));
        var send = manager.SendAsync("first", "test");
        Assert.Throws<InvalidOperationException>(() => manager.Restore(new ConversationArchive("test", null, [])));
        Assert.Throws<InvalidOperationException>(() => manager.CreateArchive("test"));
        pending.SetResult(ChatResult.Success(new ChatMessage(MessageRole.Assistant, "reply")));
        await send.WaitAsync(TimeSpan.FromSeconds(5));
    }

    private sealed class RecordingService(Task<ChatResult>? pending = null) : IChatService
    {
        public IReadOnlyList<ChatMessage> Messages { get; private set; } = [];
        public Task<ChatResult> SendAsync(IReadOnlyList<ChatMessage> messages, string model, CancellationToken token)
        {
            Messages = messages;
            return pending ?? Task.FromResult(ChatResult.Success(new ChatMessage(MessageRole.Assistant, "reply")));
        }
    }
}
