using Chatbot.App.Presentation;
using Chatbot.Core;
using Xunit;

namespace Chatbot.App.Tests;

public sealed class ChatSessionTests
{
    private const string Model = "test-model";
    private static readonly TimeSpan TestTimeout = TimeSpan.FromSeconds(5);

    [Fact]
    public async Task PendingDraftAndBusyStateThenSuccessfulReply()
    {
        var response = Pending();
        var service = new FakeService((_, _) => response.Task);
        var session = CreateSession(service);

        Assert.False(session.CanSend);
        session.UpdateDraft("مرحبا — Türkçe");
        Assert.True(session.CanSend);

        var send = session.SendAsync();
        Assert.True(session.IsBusy);
        Assert.True(session.CanCancel);
        Assert.False(session.CanSend);
        Assert.Equal("مرحبا — Türkçe", session.PendingText);
        Assert.Empty(session.Messages);
        Assert.Equal(ChatStatusKind.Working, session.StatusKind);

        session.UpdateDraft("must not replace pending draft");
        await session.SendAsync(); // Duplicate Send is ignored.
        Assert.Equal("مرحبا — Türkçe", session.Draft);
        Assert.Equal(1, service.Calls);

        response.SetResult(Reply("synthetic reply"));
        await send.WaitAsync(TestTimeout);

        Assert.False(session.IsBusy);
        Assert.False(session.CanCancel);
        Assert.False(session.CanSend);
        Assert.Empty(session.Draft);
        Assert.Null(session.PendingText);
        Assert.Equal(ChatStatusKind.Success, session.StatusKind);
        Assert.Equal(new[] { "مرحبا — Türkçe", "synthetic reply" }, session.Messages.Select(x => x.Content));
    }

    [Fact]
    public async Task FailedSendPreservesDraftAndHistoryForRetry()
    {
        var call = 0;
        var service = new FakeService((_, _) => Task.FromResult(++call == 2
            ? ChatResult.Failure(ChatError.Unreachable) : Reply("synthetic reply")));
        var session = CreateSession(service);

        session.UpdateDraft("first");
        await session.SendAsync();
        session.UpdateDraft("retry this");
        await session.SendAsync();

        Assert.Equal(2, session.Messages.Count);
        Assert.Equal("retry this", session.Draft);
        Assert.True(session.CanSend);
        Assert.False(session.IsBusy);
        Assert.Null(session.PendingText);
        Assert.Equal(ChatStatusKind.Error, session.StatusKind);
        Assert.Contains("Ollama", session.StatusText);
        await session.SendAsync();

        Assert.Equal(new[] { "first", "synthetic reply", "retry this", "synthetic reply" },
            session.Messages.Select(x => x.Content));
        Assert.Equal(new[] { "first", "synthetic reply", "retry this" }, service.Requests[2].Select(x => x.Content));
        Assert.Empty(session.Draft);
    }

    [Fact]
    public async Task CancelSignalsProviderAndKeepsDraft()
    {
        var response = Pending();
        var service = new FakeService((_, token) => response.Task.WaitAsync(token));
        var session = CreateSession(service);
        session.UpdateDraft("draft");
        var send = session.SendAsync();

        session.Cancel();
        Assert.True(service.LastToken.IsCancellationRequested);
        Assert.False(session.CanCancel);
        await send.WaitAsync(TestTimeout);

        Assert.Equal("draft", session.Draft);
        Assert.Null(session.PendingText);
        Assert.Empty(session.Messages);
        Assert.False(session.IsBusy);
        Assert.True(session.CanSend);
        Assert.Equal(ChatStatusKind.Warning, session.StatusKind);
    }

    [Fact]
    public async Task ClearWhileWaitingRejectsLateReplyAndResetsDraft()
    {
        var response = Pending();
        var service = new FakeService((_, _) => response.Task); // Deliberately ignores cancellation.
        var session = CreateSession(service);
        session.UpdateDraft("old message");
        var send = session.SendAsync();

        session.Clear();
        Assert.True(service.LastToken.IsCancellationRequested);
        Assert.True(session.IsBusy);
        Assert.False(session.CanSend);
        Assert.False(session.CanClear);
        Assert.Empty(session.Draft);
        Assert.Null(session.PendingText);
        Assert.Empty(session.Messages);

        response.SetResult(Reply("late stale reply"));
        await send.WaitAsync(TestTimeout);

        Assert.Empty(session.Messages);
        Assert.Empty(session.Draft);
        Assert.False(session.IsBusy);
        Assert.Equal("Conversation cleared.", session.StatusText);
    }

    [Fact]
    public async Task ClearCommittedConversationMakesNextRequestFresh()
    {
        var service = new FakeService((_, _) => Task.FromResult(Reply("synthetic reply")));
        var session = CreateSession(service);

        session.UpdateDraft("first");
        await session.SendAsync();
        Assert.True(session.CanClear);
        session.Clear();
        Assert.Empty(session.Messages);
        Assert.Empty(session.Draft);
        Assert.False(session.CanClear);

        session.UpdateDraft("new");
        await session.SendAsync();

        Assert.Single(service.Requests[1]);
        Assert.Equal("new", service.Requests[1][0].Content);
    }

    [Fact]
    public async Task CloseCancelsActiveWorkAndPreventsFurtherInteractions()
    {
        var response = Pending();
        var service = new FakeService((_, token) => response.Task.WaitAsync(token));
        var session = CreateSession(service);
        session.UpdateDraft("active");
        var send = session.SendAsync();
        session.BeginClose();

        Assert.True(session.IsClosing);
        Assert.True(service.LastToken.IsCancellationRequested);
        Assert.False(session.CanSend);
        Assert.False(session.CanClear);
        Assert.False(session.CanCancel);
        await send.WaitAsync(TestTimeout);

        Assert.False(session.IsBusy);
        Assert.Empty(session.Messages);
        await session.SendAsync();
        Assert.Equal(1, service.Calls);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" \t\n")]
    public async Task BlankDraftDoesNotInvokeProvider(string draft)
    {
        var service = new FakeService((_, _) => throw new InvalidOperationException("must not be called"));
        var session = CreateSession(service);
        session.UpdateDraft(draft);

        Assert.False(session.CanSend);
        await session.SendAsync();
        Assert.Equal(0, service.Calls);
    }

    [Fact]
    public async Task OversizedDraftDoesNotInvokeProvider()
    {
        var service = new FakeService((_, _) => throw new InvalidOperationException("must not be called"));
        var session = CreateSession(service);
        session.UpdateDraft(new string('x', MessageValidator.MaxUserMessageLength + 1));

        Assert.False(session.CanSend);
        await session.SendAsync();
        Assert.Equal(0, service.Calls);
    }

    [Theory]
    [InlineData(ChatError.Unreachable, "Start the local server")]
    [InlineData(ChatError.ModelNotFound, "ollama pull")]
    [InlineData(ChatError.Timeout, "timed out")]
    [InlineData(ChatError.ProviderRejected, "rejected")]
    [InlineData(ChatError.InvalidResponse, "invalid reply")]
    [InlineData(ChatError.Cancelled, "kept for retry")]
    [InlineData(ChatError.Unexpected, "try again")]
    public async Task FailureStatusIsActionableAndDoesNotCreateReply(ChatError error, string expected)
    {
        var service = new FakeService((_, _) => Task.FromResult(ChatResult.Failure(error)));
        var session = CreateSession(service);
        session.UpdateDraft("draft");
        await session.SendAsync();

        Assert.Contains(expected, session.StatusText);
        Assert.Empty(session.Messages);
        Assert.Equal("draft", session.Draft);
        Assert.False(session.IsBusy);
        Assert.True(session.CanSend);
    }

    [Fact]
    public void RejectsBlankModel()
    {
        var service = new FakeService((_, _) => Task.FromResult(Reply("synthetic reply")));
        Assert.Throws<ArgumentException>(() => new ChatSession(new ConversationManager(service), " "));
    }

    private static ChatSession CreateSession(FakeService service) =>
        new(new ConversationManager(service), Model);

    private static ChatResult Reply(string text) =>
        ChatResult.Success(new ChatMessage(MessageRole.Assistant, text));

    private static TaskCompletionSource<ChatResult> Pending() =>
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    private sealed class FakeService(
        Func<IReadOnlyList<ChatMessage>, CancellationToken, Task<ChatResult>> send) : IChatService
    {
        public int Calls { get; private set; }
        public CancellationToken LastToken { get; private set; }
        public List<IReadOnlyList<ChatMessage>> Requests { get; } = [];

        public Task<ChatResult> SendAsync(IReadOnlyList<ChatMessage> messages, string model, CancellationToken cancellationToken)
        {
            Calls++;
            LastToken = cancellationToken;
            Requests.Add(messages);
            return send(messages, cancellationToken);
        }
    }
}
