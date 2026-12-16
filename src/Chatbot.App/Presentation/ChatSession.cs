using Chatbot.Core;

namespace Chatbot.App.Presentation;

public enum ChatStatusKind
{
    Neutral,
    Working,
    Success,
    Warning,
    Error
}

/// <summary>
/// Presentation state for one form. Invoke from its UI thread; awaits preserve that context.
/// The conversation manager alone owns committed messages.
/// </summary>
public sealed partial class ChatSession
{
    private readonly ConversationManager _manager;
    private CancellationTokenSource? _activeRequest;
    private bool _cancelRequested;
    private bool _clearRequested;
    private bool _isSending;
    private readonly IModelCatalog? _catalog;
    private readonly IConversationStore? _store;

    public ChatSession(ConversationManager manager, string model, IModelCatalog? catalog = null,
        IConversationStore? store = null)
    {
        _manager = manager ?? throw new ArgumentNullException(nameof(manager));
        if (!MessageValidator.IsValidModel(model))
            throw new ArgumentException("A model is required.", nameof(model));
        Model = model.Trim();
        _catalog = catalog;
        _store = store;
    }

    public string Model { get; private set; }
    public string Draft { get; private set; } = string.Empty;
    public string? PendingText { get; private set; }
    public IReadOnlyList<ChatMessage> Messages => _manager.Current.Messages;
    public string StatusText { get; private set; } = "Ready to send. Start Ollama with the downloaded model and cloud features disabled.";
    public ChatStatusKind StatusKind { get; private set; } = ChatStatusKind.Neutral;
    public bool IsBusy => _activeRequest is not null;
    public bool IsClosing { get; private set; }
    public bool CanSend => !IsBusy && !IsClosing && MessageValidator.IsValidUserMessage(Draft);
    public bool CanCancel => IsBusy && !_cancelRequested && !_clearRequested && !IsClosing;
    public bool CanClear => !IsClosing && !_clearRequested && (!IsBusy || _isSending) &&
        (IsBusy || Draft.Length > 0 || Messages.Count > 0);

    public void UpdateDraft(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (!IsBusy && !IsClosing)
            Draft = text;
    }

    public async Task SendAsync()
    {
        if (!CanSend)
            return;

        var source = new CancellationTokenSource();
        _activeRequest = source;
        _isSending = true;
        PendingText = Draft;
        SetStatus(ChatStatusKind.Working, "Waiting for Ollama to generate a reply…");

        ChatResult result;
        try
        {
            result = await _manager.SendAsync(Draft, Model, source.Token);
        }
        catch (Exception)
        {
            // The normal service contract returns typed errors. Keep a safe fallback at the presentation boundary.
            result = ChatResult.Failure(source.IsCancellationRequested ? ChatError.Cancelled : ChatError.Unexpected);
        }

        try
        {
            if (IsClosing)
                return;
            if (_clearRequested)
            {
                SetStatus(ChatStatusKind.Neutral, "Conversation cleared.");
                return;
            }
            if (result.IsSuccess)
            {
                Draft = string.Empty;
                SetStatus(ChatStatusKind.Success, "Reply received.");
            }
            else
            {
                var error = result.Error ?? ChatError.Unexpected;
                SetStatus(error == ChatError.Cancelled ? ChatStatusKind.Warning : ChatStatusKind.Error,
                    ChatErrorText.For(error));
            }
        }
        finally
        {
            PendingText = null;
            _activeRequest = null;
            _isSending = false;
            _cancelRequested = false;
            _clearRequested = false;
            source.Dispose();
        }
    }

    public void Cancel()
    {
        if (!CanCancel)
            return;

        _cancelRequested = true;
        SetStatus(ChatStatusKind.Working, "Cancelling operation…");
        SignalCancellation();
    }

    public void Clear()
    {
        if (!CanClear)
            return;

        _manager.Clear();
        Draft = string.Empty;
        PendingText = null;
        _clearRequested = IsBusy;
        SetStatus(IsBusy ? ChatStatusKind.Working : ChatStatusKind.Neutral,
            IsBusy ? "Conversation cleared. Waiting for cancellation…" : "Conversation cleared.");
        SignalCancellation();
    }

    public void BeginClose()
    {
        IsClosing = true;
        SetStatus(ChatStatusKind.Working, "Closing after the active request ends…");
        SignalCancellation();
    }

    private void SignalCancellation()
    {
        try
        {
            _activeRequest?.Cancel();
        }
        catch (AggregateException)
        {
            // The token is still cancelled; wait for the request to settle without exposing callback details.
            SetStatus(ChatStatusKind.Warning, "Cancellation requested. Waiting for the request to finish…");
        }
    }

    private void SetStatus(ChatStatusKind kind, string text)
    {
        StatusKind = kind;
        StatusText = text;
    }
}
