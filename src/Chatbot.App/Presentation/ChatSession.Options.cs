using Chatbot.Core;

namespace Chatbot.App.Presentation;

public sealed partial class ChatSession
{
    public string? SystemPrompt => _manager.SystemPrompt;
    public IReadOnlyList<string> AvailableModels { get; private set; } = Array.Empty<string>();
    public bool CanConfigure => !IsBusy && !IsClosing && _catalog is not null;
    public bool CanSave => !IsBusy && !IsClosing && _store is not null && Messages.Count > 0;
    public bool CanLoad => !IsBusy && !IsClosing && _store is not null;
    public bool CanDeleteSaved => CanLoad;

    public async Task<ModelCatalogResult?> RefreshModelsAsync()
    {
        if (!CanConfigure)
            return null;

        using var source = new CancellationTokenSource();
        _activeRequest = source;
        SetStatus(ChatStatusKind.Working, "Checking models installed in Ollama…");

        try
        {
            ModelCatalogResult result;
            try
            {
                result = await _catalog!.ListAsync(source.Token);
                if (source.IsCancellationRequested)
                    result = ModelCatalogResult.Failure(ChatError.Cancelled);
            }
            catch (Exception)
            {
                result = ModelCatalogResult.Failure(source.IsCancellationRequested ? ChatError.Cancelled : ChatError.Unexpected);
            }

            if (IsClosing)
                return null;

            AvailableModels = result.Models;
            SetStatus(result.IsSuccess ? ChatStatusKind.Neutral : ChatStatusKind.Warning,
                result.IsSuccess
                    ? (result.Models.Count == 0 ? "No supported local models reported by Ollama." : "Model list refreshed.")
                    : "Model list unavailable. The current model is not verified.");
            return result;
        }
        finally
        {
            _activeRequest = null;
            _cancelRequested = false;
        }
    }

    /// <summary>Changing model or prompt starts a fresh conversation; the caller confirms first.</summary>
    public bool ApplySettings(string model, string? systemPrompt)
    {
        if (!CanConfigure || !MessageValidator.IsValidModel(model) ||
            (systemPrompt?.Length ?? 0) > ConversationArchive.MaxSystemPromptLength)
            return false;

        var tag = model.Trim();
        if (tag != Model && !AvailableModels.Contains(tag, StringComparer.Ordinal))
            return false;

        var prompt = string.IsNullOrWhiteSpace(systemPrompt) ? null : systemPrompt;
        if (tag == Model && prompt == SystemPrompt)
            return true;

        _manager.Restore(new ConversationArchive(tag, prompt, Array.Empty<ChatMessage>()));
        Model = tag;
        Draft = string.Empty;
        SetStatus(ChatStatusKind.Neutral, "Settings applied. New conversation.");
        return true;
    }

    public Task SaveAsync() => !CanSave ? Task.CompletedTask :
        RunStoreOperationAsync("Saving committed conversation…", "Saved local conversation.",
            token => _store!.SaveAsync(_manager.CreateArchive(Model), token));

    public Task LoadAsync() => !CanLoad ? Task.CompletedTask :
        RunStoreOperationAsync("Loading saved conversation…", "Loaded saved conversation. Review model and prompt before sending.",
            async token =>
            {
                var archive = await _store!.LoadAsync(token);
                token.ThrowIfCancellationRequested();
                if (IsClosing)
                    return;

                _manager.Restore(archive);
                Model = archive.Model;
                Draft = string.Empty;
            });

    public Task DeleteSavedAsync() => !CanDeleteSaved ? Task.CompletedTask :
        RunStoreOperationAsync("Deleting local saved copy…", "Saved copy removed (or already absent). Current chat is unchanged.",
            token => _store!.DeleteAsync(token));

    private async Task RunStoreOperationAsync(string working, string success, Func<CancellationToken, Task> operation)
    {
        using var source = new CancellationTokenSource();
        _activeRequest = source;
        SetStatus(ChatStatusKind.Working, working);

        try
        {
            await operation(source.Token);
            if (!IsClosing)
                SetStatus(ChatStatusKind.Success, success);
        }
        catch (OperationCanceledException)
        {
            if (!IsClosing)
                SetStatus(ChatStatusKind.Warning, "File operation cancelled.");
        }
        catch (Exception ex)
        {
            if (!IsClosing)
                SetStatus(ChatStatusKind.Error, ex switch
                {
                    FileNotFoundException or DirectoryNotFoundException => "No saved conversation found.",
                    InvalidDataException => "Saved conversation is invalid, unsupported, or too large. Current chat is unchanged.",
                    UnauthorizedAccessException => "Access to the local conversation file was denied.",
                    IOException => "Could not complete the local file operation. Check storage and try again.",
                    _ => "Could not complete the local file operation."
                });
        }
        finally
        {
            _activeRequest = null;
            _cancelRequested = false;
        }
    }
}
