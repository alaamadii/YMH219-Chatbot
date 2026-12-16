namespace Chatbot.Core;

/// <summary>Coordinates one committed conversation and its asynchronous provider requests.</summary>
public sealed class ConversationManager
{
    private readonly IChatService _chatService;
    private ChatMessage? _systemMessage;
    private readonly object _gate = new();
    private Conversation _conversation = Conversation.Empty();
    private object? _activeRequest;

    public ConversationManager(IChatService chatService, string? systemPrompt = null)
    {
        _chatService = chatService ?? throw new ArgumentNullException(nameof(chatService));
        if (systemPrompt is not null && systemPrompt.Length > ConversationArchive.MaxSystemPromptLength)
            throw new ArgumentException("System prompt is too long.", nameof(systemPrompt));
        if (!string.IsNullOrWhiteSpace(systemPrompt))
            _systemMessage = new ChatMessage(MessageRole.System, systemPrompt);
    }

    public Conversation Current
    {
        get { lock (_gate) return _conversation; }
    }

    public string? SystemPrompt
    {
        get { lock (_gate) return _systemMessage?.Content; }
    }

    public ConversationArchive CreateArchive(string model)
    {
        lock (_gate)
        {
            if (_activeRequest is not null)
                throw new InvalidOperationException("Wait for the current request before saving.");
            return new ConversationArchive(model, _systemMessage?.Content, _conversation.Messages);
        }
    }

    /// <summary>Replace only while idle, using a validated archive; no provider call is made.</summary>
    public void Restore(ConversationArchive archive)
    {
        ArgumentNullException.ThrowIfNull(archive);
        lock (_gate)
        {
            if (_activeRequest is not null)
                throw new InvalidOperationException("Wait for the current request before restoring.");
            var system = archive.SystemPrompt is null ? null : new ChatMessage(MessageRole.System, archive.SystemPrompt);
            _conversation = Conversation.FromArchive(archive);
            _systemMessage = system;
        }
    }

    public bool IsBusy
    {
        get { lock (_gate) return _activeRequest is not null; }
    }

    /// <summary>
    /// Clears committed history and invalidates the current request.
    /// The caller owns cancellation of underlying provider I/O; cancel its token on clear/close.
    /// The optional system instruction remains configured for the new conversation.
    /// </summary>
    public void Clear()
    {
        lock (_gate)
        {
            _conversation = Conversation.Empty();
            _activeRequest = null;
        }
    }

    public async Task<ChatResult> SendAsync(
        string? content, string? model, CancellationToken cancellationToken = default)
    {
        if (!MessageValidator.IsValidUserMessage(content) || !MessageValidator.IsValidModel(model))
            return ChatResult.Failure(ChatError.Validation);
        if (cancellationToken.IsCancellationRequested)
            return ChatResult.Failure(ChatError.Cancelled);

        var userMessage = new ChatMessage(MessageRole.User, content!);
        var request = new object();
        IReadOnlyList<ChatMessage> snapshot;

        lock (_gate)
        {
            if (_activeRequest is not null)
                return ChatResult.Failure(ChatError.Busy);

            var messages = new List<ChatMessage>();
            if (_systemMessage is not null)
                messages.Add(_systemMessage);
            messages.AddRange(_conversation.Messages);
            messages.Add(userMessage);
            snapshot = messages.AsReadOnly();
            _activeRequest = request;
        }

        ChatResult result;
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            result = await _chatService.SendAsync(snapshot, model!.Trim(), cancellationToken)
                .ConfigureAwait(false);
            // Defend against a broken provider implementation returning null.
            result ??= ChatResult.Failure(ChatError.InvalidResponse);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            result = ChatResult.Failure(ChatError.Cancelled);
        }
        catch (Exception)
        {
            // The adapter should classify known failures. Never leak provider exception text.
            result = ChatResult.Failure(ChatError.Unexpected);
        }

        lock (_gate)
        {
            // A clear may have allowed a new request. Never reset its busy state or append old results.
            if (!ReferenceEquals(_activeRequest, request))
                return ChatResult.Failure(ChatError.Cancelled);

            try
            {
                if (cancellationToken.IsCancellationRequested)
                    return ChatResult.Failure(ChatError.Cancelled);

                if (result.AssistantMessage is { } assistant)
                    _conversation = _conversation.AppendTurn(userMessage, assistant);

                return result;
            }
            finally
            {
                _activeRequest = null;
            }
        }
    }
}
