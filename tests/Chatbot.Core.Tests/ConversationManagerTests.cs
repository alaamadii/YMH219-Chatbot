using Xunit;

namespace Chatbot.Core.Tests;

public sealed class ConversationManagerTests
{
    private const string Model = "test-model";
    private static readonly TimeSpan TestTimeout = TimeSpan.FromSeconds(5);

    [Fact]
    public async Task SubsequentRequestIncludesPriorTurnsAndPreservesUnicode()
    {
        var service = new FakeService((_, _, _) => Task.FromResult(Reply("yanıt")));
        var manager = new ConversationManager(service);
        var initial = manager.Current;

        Assert.True((await manager.SendAsync("مرحبا", Model)).IsSuccess);
        var first = manager.Current;
        Assert.True((await manager.SendAsync("  devam et  ", " test-model ")).IsSuccess);

        Assert.Empty(initial.Messages);
        Assert.Equal(initial.Id, manager.Current.Id);
        Assert.Equal(initial.CreatedAtUtc, manager.Current.CreatedAtUtc);
        Assert.Equal(new[] { MessageRole.User }, service.Requests[0].Messages.Select(m => m.Role));
        Assert.Equal(new[] { MessageRole.User, MessageRole.Assistant, MessageRole.User },
            service.Requests[1].Messages.Select(m => m.Role));
        Assert.Equal(new[] { "مرحبا", "yanıt", "  devam et  " },
            service.Requests[1].Messages.Select(m => m.Content));
        Assert.Equal(Model, service.Requests[1].Model);
        Assert.Equal(2, first.Messages.Count);
        Assert.Equal(4, manager.Current.Messages.Count);
        Assert.False(manager.IsBusy);
    }

    [Fact]
    public async Task RequestAndHistoryCannotBeMutatedByConsumer()
    {
        var service = new FakeService((_, _, _) => Task.FromResult(Reply("reply")));
        var manager = new ConversationManager(service);
        await manager.SendAsync("first", Model);

        var request = Assert.IsAssignableFrom<IList<ChatMessage>>(service.Requests[0].Messages);
        var history = Assert.IsAssignableFrom<IList<ChatMessage>>(manager.Current.Messages);
        var injected = new ChatMessage(MessageRole.User, "injected");

        Assert.Throws<NotSupportedException>(() => request.Add(injected));
        Assert.Throws<NotSupportedException>(() => { history[0] = injected; });
        Assert.Equal("first", manager.Current.Messages[0].Content);
    }

    [Fact]
    public async Task OptionalSystemInstructionIsFirstOnceAndRetainedAfterClear()
    {
        var service = new FakeService((_, _, _) => Task.FromResult(Reply("reply")));
        var manager = new ConversationManager(service, "Be a study assistant.");
        await manager.SendAsync("first", Model);
        await manager.SendAsync("second", Model);

        Assert.Equal(new[] { MessageRole.System, MessageRole.User, MessageRole.Assistant, MessageRole.User },
            service.Requests[1].Messages.Select(m => m.Role));
        Assert.DoesNotContain(manager.Current.Messages, m => m.Role == MessageRole.System);

        var old = manager.Current;
        manager.Clear();
        Assert.Empty(manager.Current.Messages);
        Assert.NotEqual(old.Id, manager.Current.Id);
        Assert.Equal(4, old.Messages.Count);
        await manager.SendAsync("fresh", Model);

        Assert.Equal(new[] { MessageRole.System, MessageRole.User },
            service.Requests[2].Messages.Select(m => m.Role));
        Assert.Equal("Be a study assistant.", service.Requests[2].Messages[0].Content);
    }

    [Theory]
    [InlineData(null, Model)]
    [InlineData("", Model)]
    [InlineData(" \t", Model)]
    [InlineData("valid", null)]
    [InlineData("valid", " ")]
    public async Task InvalidInputNeverCallsProvider(string? text, string? model)
    {
        var service = new FakeService((_, _, _) => Task.FromResult(Reply("reply")));
        var manager = new ConversationManager(service);

        Assert.Equal<ChatError?>(ChatError.Validation, (await manager.SendAsync(text, model)).Error);
        Assert.Empty(service.Requests);
        Assert.Empty(manager.Current.Messages);
        Assert.False(manager.IsBusy);
    }

    [Fact]
    public async Task OversizeInputNeverCallsProvider()
    {
        var service = new FakeService((_, _, _) => Task.FromResult(Reply("reply")));
        var manager = new ConversationManager(service);

        var result = await manager.SendAsync(new string('x', MessageValidator.MaxUserMessageLength + 1), Model);

        Assert.Equal<ChatError?>(ChatError.Validation, result.Error);
        Assert.Empty(service.Requests);
    }

    [Theory]
    [InlineData(ChatError.Validation)]
    [InlineData(ChatError.Unreachable)]
    [InlineData(ChatError.Timeout)]
    [InlineData(ChatError.ModelNotFound)]
    [InlineData(ChatError.ProviderRejected)]
    [InlineData(ChatError.InvalidResponse)]
    [InlineData(ChatError.Cancelled)]
    [InlineData(ChatError.Unexpected)]
    public async Task FailedTurnPreservesHistoryAndCanBeRetried(ChatError error)
    {
        var call = 0;
        var service = new FakeService((_, _, _) =>
            Task.FromResult(++call == 2 ? ChatResult.Failure(error) : Reply("reply")));
        var manager = new ConversationManager(service);
        await manager.SendAsync("first", Model);
        var before = manager.Current;

        var failure = await manager.SendAsync("retry me", Model);

        Assert.Equal<ChatError?>(error, failure.Error);
        Assert.Null(failure.AssistantMessage);
        Assert.Same(before, manager.Current);
        Assert.False(manager.IsBusy);
        Assert.True((await manager.SendAsync("retry me", Model)).IsSuccess);
        Assert.Equal(new[] { "first", "reply", "retry me" },
            service.Requests[2].Messages.Select(m => m.Content));
        Assert.Equal(4, manager.Current.Messages.Count);
    }

    [Fact]
    public async Task PreCancelledRequestDoesNotCallProvider()
    {
        var service = new FakeService((_, _, _) => Task.FromResult(Reply("reply")));
        var manager = new ConversationManager(service);
        using var source = new CancellationTokenSource();
        source.Cancel();

        var result = await manager.SendAsync("test", Model, source.Token);

        Assert.Equal<ChatError?>(ChatError.Cancelled, result.Error);
        Assert.Empty(service.Requests);
        Assert.False(manager.IsBusy);
    }

    [Fact]
    public async Task CancellationIsForwardedAndDoesNotCommitHistory()
    {
        var pending = Pending();
        var service = new FakeService((_, _, token) => pending.Task.WaitAsync(token));
        var manager = new ConversationManager(service);
        using var source = new CancellationTokenSource();

        var send = manager.SendAsync("test", Model, source.Token);
        Assert.Equal(source.Token, service.Requests[0].Token);
        Assert.True(manager.IsBusy);
        source.Cancel();

        var result = await send.WaitAsync(TestTimeout);
        Assert.Equal<ChatError?>(ChatError.Cancelled, result.Error);
        Assert.Empty(manager.Current.Messages);
        Assert.False(manager.IsBusy);
    }

    [Fact]
    public async Task LateProviderSuccessAfterCancellationIsDiscarded()
    {
        var pending = Pending();
        var service = new FakeService((_, _, _) => pending.Task);
        var manager = new ConversationManager(service);
        using var source = new CancellationTokenSource();

        var send = manager.SendAsync("test", Model, source.Token);
        source.Cancel();
        pending.SetResult(Reply("late reply"));

        Assert.Equal<ChatError?>(ChatError.Cancelled, (await send.WaitAsync(TestTimeout)).Error);
        Assert.Empty(manager.Current.Messages);
        Assert.False(manager.IsBusy);
    }

    [Fact]
    public async Task ConcurrentSendIsRejectedWithoutDuplicateRequests()
    {
        var pending = Pending();
        var service = new FakeService((_, _, _) => pending.Task);
        var manager = new ConversationManager(service);

        var first = manager.SendAsync("first", Model);
        Assert.Equal<ChatError?>(ChatError.Busy, (await manager.SendAsync("second", Model)).Error);
        Assert.Single(service.Requests);
        pending.SetResult(Reply("reply"));

        Assert.True((await first.WaitAsync(TestTimeout)).IsSuccess);
        Assert.Equal(2, manager.Current.Messages.Count);
        Assert.False(manager.IsBusy);
    }

    [Fact]
    public async Task ClearInvalidatesOldResultWithoutChangingNewRequestState()
    {
        var oldResponse = Pending();
        var newResponse = Pending();
        var calls = 0;
        var service = new FakeService((_, _, _) => ++calls == 1 ? oldResponse.Task : newResponse.Task);
        var manager = new ConversationManager(service);
        var original = manager.Current.Id;

        var oldSend = manager.SendAsync("old", Model);
        manager.Clear();
        Assert.NotEqual(original, manager.Current.Id);
        Assert.False(manager.IsBusy);

        var newSend = manager.SendAsync("new", Model);
        oldResponse.SetResult(Reply("stale"));
        Assert.Equal<ChatError?>(ChatError.Cancelled, (await oldSend.WaitAsync(TestTimeout)).Error);
        Assert.True(manager.IsBusy);
        Assert.Empty(manager.Current.Messages);
        Assert.Single(service.Requests[1].Messages);

        newResponse.SetResult(Reply("fresh reply"));
        Assert.True((await newSend.WaitAsync(TestTimeout)).IsSuccess);
        Assert.Equal(new[] { "new", "fresh reply" }, manager.Current.Messages.Select(m => m.Content));
        Assert.False(manager.IsBusy);
    }

    [Fact]
    public async Task UnexpectedProviderExceptionIsSanitizedAndManagerRecovers()
    {
        var call = 0;
        var service = new FakeService((_, _, _) => ++call == 1
            ? throw new InvalidOperationException("private provider text")
            : Task.FromResult(Reply("reply")));
        var manager = new ConversationManager(service);

        Assert.Equal<ChatError?>(ChatError.Unexpected, (await manager.SendAsync("first", Model)).Error);
        Assert.Empty(manager.Current.Messages);
        Assert.False(manager.IsBusy);
        Assert.True((await manager.SendAsync("second", Model)).IsSuccess);
    }

    [Fact]
    public async Task NullProviderResultIsInvalidResponse()
    {
        var service = new FakeService((_, _, _) => Task.FromResult<ChatResult>(null!));
        var manager = new ConversationManager(service);

        Assert.Equal<ChatError?>(ChatError.InvalidResponse, (await manager.SendAsync("test", Model)).Error);
        Assert.Empty(manager.Current.Messages);
        Assert.False(manager.IsBusy);
    }

    private static ChatResult Reply(string text) => ChatResult.Success(new ChatMessage(MessageRole.Assistant, text));

    private static TaskCompletionSource<ChatResult> Pending() =>
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    private sealed class FakeService(
        Func<IReadOnlyList<ChatMessage>, string, CancellationToken, Task<ChatResult>> handler) : IChatService
    {
        public List<(IReadOnlyList<ChatMessage> Messages, string Model, CancellationToken Token)> Requests { get; } = [];

        public Task<ChatResult> SendAsync(IReadOnlyList<ChatMessage> messages, string model,
            CancellationToken cancellationToken)
        {
            Requests.Add((messages, model, cancellationToken));
            return handler(messages, model, cancellationToken);
        }
    }
}
