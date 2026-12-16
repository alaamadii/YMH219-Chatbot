using Chatbot.App.Presentation;
using Chatbot.Core;
using Xunit;

namespace Chatbot.App.Tests;

public sealed class ChatSessionOptionsTests
{
    [Fact]
    public async Task ModelAndPromptChangeRequiresDiscoveredModelAndResetsConversation()
    {
        var service = new RecordingService();
        var session = new ChatSession(new ConversationManager(service), "first-model", new FakeCatalog());
        session.UpdateDraft("first");
        await session.SendAsync();
        session.UpdateDraft("unsent");
        await session.RefreshModelsAsync();

        Assert.False(session.ApplySettings("invented-model", "role"));
        Assert.Equal(2, session.Messages.Count);
        Assert.Equal("unsent", session.Draft);
        Assert.True(session.ApplySettings("second-model", "Study role"));

        Assert.Empty(session.Messages);
        Assert.Empty(session.Draft);
        Assert.Equal("second-model", session.Model);
        Assert.Equal("Study role", session.SystemPrompt);

        session.UpdateDraft("new question");
        await session.SendAsync();
        Assert.Equal("second-model", service.Model);
        Assert.Equal(new[] { "Study role", "new question" }, service.Messages.Select(x => x.Content));
    }

    [Fact]
    public async Task ExplicitSaveLoadAndDeleteRestoreSettingsWithoutSending()
    {
        var provider = new RecordingService();
        var store = new MemoryStore();
        var session = new ChatSession(new ConversationManager(provider), "first-model", new FakeCatalog(), store);
        await session.RefreshModelsAsync();
        Assert.True(session.ApplySettings("second-model", "role"));
        session.UpdateDraft("question");
        await session.SendAsync();
        session.UpdateDraft("not committed");

        Assert.True(session.CanSave);
        await session.SaveAsync();
        Assert.Equal(2, store.Archive!.Messages.Count);
        Assert.DoesNotContain(store.Archive.Messages, message => message.Content == "not committed");
        session.Clear();
        Assert.True(session.ApplySettings("first-model", null));
        await session.LoadAsync();
        Assert.Equal("second-model", session.Model);
        Assert.Equal("role", session.SystemPrompt);
        Assert.Equal(2, session.Messages.Count);
        Assert.Empty(session.Draft);
        Assert.Equal(1, provider.Calls);

        await session.DeleteSavedAsync();
        Assert.Null(store.Archive);
        Assert.Equal(2, session.Messages.Count);
    }

    [Fact]
    public async Task MissingArchiveDoesNotEraseCurrentChatOrDraft()
    {
        var provider = new RecordingService();
        var session = new ChatSession(new ConversationManager(provider), "first-model", store: new MemoryStore());
        session.UpdateDraft("first");
        await session.SendAsync();
        session.UpdateDraft("draft");

        await session.LoadAsync();

        Assert.Equal(2, session.Messages.Count);
        Assert.Equal("draft", session.Draft);
        Assert.Equal(ChatStatusKind.Error, session.StatusKind);
        Assert.False(session.IsBusy);
    }

    [Fact]
    public async Task LoadingBlocksSendAndCanBeCancelledWithoutReplacingHistory()
    {
        var pending = new TaskCompletionSource<ConversationArchive>(TaskCreationOptions.RunContinuationsAsynchronously);
        var store = new MemoryStore(pending.Task);
        var session = new ChatSession(new ConversationManager(new RecordingService()), "first-model", store: store);
        session.UpdateDraft("draft");
        var loading = session.LoadAsync();

        Assert.True(session.IsBusy);
        Assert.False(session.CanSend);
        Assert.False(session.CanClear);
        Assert.True(session.CanCancel);
        session.Cancel();
        await loading.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.Equal("draft", session.Draft);
        Assert.True(session.CanSend);
        Assert.Equal(ChatStatusKind.Warning, session.StatusKind);
    }

    private sealed class FakeCatalog : IModelCatalog
    {
        public Task<ModelCatalogResult> ListAsync(CancellationToken cancellationToken) =>
            Task.FromResult(ModelCatalogResult.Success(["first-model", "second-model"]));
    }

    private sealed class RecordingService : IChatService
    {
        public int Calls { get; private set; }
        public string? Model { get; private set; }
        public IReadOnlyList<ChatMessage> Messages { get; private set; } = [];
        public Task<ChatResult> SendAsync(IReadOnlyList<ChatMessage> messages, string model, CancellationToken token)
        {
            Calls++;
            Model = model;
            Messages = messages;
            return Task.FromResult(ChatResult.Success(new ChatMessage(MessageRole.Assistant, "synthetic")));
        }
    }

    private sealed class MemoryStore(Task<ConversationArchive>? pendingLoad = null) : IConversationStore
    {
        public ConversationArchive? Archive { get; private set; }
        public Task SaveAsync(ConversationArchive archive, CancellationToken token)
        {
            Archive = archive;
            return Task.CompletedTask;
        }
        public Task<ConversationArchive> LoadAsync(CancellationToken token) =>
            pendingLoad?.WaitAsync(token) ?? Task.FromResult(Archive ?? throw new FileNotFoundException());
        public Task DeleteAsync(CancellationToken token)
        {
            Archive = null;
            return Task.CompletedTask;
        }
    }
}
