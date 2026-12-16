using Chatbot.App.Presentation;
using Chatbot.Core;

namespace Chatbot.App.Forms;

public partial class MainForm : Form
{
    private readonly ChatSession? _session;
    private bool _syncingDraft;

    // Parameterless constructor supports the Windows Forms designer only.
    public MainForm()
    {
        InitializeComponent();
    }

    public MainForm(ChatSession session) : this()
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));
        RenderConversation();
        ApplyState();
    }

    private async void btnSend_Click(object? sender, EventArgs e) => await SendFromUiAsync();

    private async void txtMessage_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter || e.Shift || e.Control || e.Alt)
            return;

        e.Handled = true;
        e.SuppressKeyPress = true;
        await SendFromUiAsync();
    }

    private void txtMessage_TextChanged(object? sender, EventArgs e)
    {
        if (_syncingDraft || _session is null)
            return;

        _session.UpdateDraft(txtMessage.Text);
        ApplyState();
    }

    private async Task SendFromUiAsync()
    {
        if (_session is null || !_session.CanSend)
            return;

        // SendAsync sets PendingText and busy state synchronously before its first incomplete await.
        var send = _session.SendAsync();
        RenderConversation();
        ApplyState();
        await send;

        if (IsDisposed || Disposing)
            return;
        if (_session.IsClosing)
        {
            Close();
            return;
        }

        RenderConversation();
        ApplyState();
        txtMessage.Focus();
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        _session?.Cancel();
        ApplyState();
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        if (_session is null || !_session.CanClear)
            return;

        var answer = MessageBox.Show(this,
            "Clear the conversation and current draft? Any active request will be cancelled.",
            "Clear conversation", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes || !_session.CanClear)
            return;

        _session.Clear();
        RenderConversation();
        ApplyState();
        if (!_session.IsBusy)
            txtMessage.Focus();
    }

    private void btnOptions_Click(object? sender, EventArgs e)
    {
        if (_session is not null && !_session.IsBusy && !_session.IsClosing)
            optionsMenu.Show(btnOptions, new Point(0, btnOptions.Height));
    }

    private async void settings_Click(object? sender, EventArgs e)
    {
        if (_session is null || !_session.CanConfigure)
            return;

        var refresh = _session.RefreshModelsAsync();
        ApplyState();
        var result = await refresh;
        if (!CompleteOptionOperation() || result is null || result.Error == ChatError.Cancelled)
            return;

        using var dialog = new SettingsDialog(_session.Model, _session.SystemPrompt, result);
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;
        if (dialog.Model == _session.Model && dialog.SystemPrompt == _session.SystemPrompt)
            return;

        if ((_session.Messages.Count > 0 || _session.Draft.Length > 0) &&
            !Confirm("Changing the model or prompt starts a new conversation and discards the current draft. Continue?", "New conversation"))
            return;

        _session.ApplySettings(dialog.Model, dialog.SystemPrompt);
        RenderConversation();
        ApplyState();
    }

    private async void save_Click(object? sender, EventArgs e)
    {
        if (_session is null || !_session.CanSave ||
            !Confirm("Save committed messages, model and system prompt in one unencrypted JSON file under LocalAppData? This replaces any prior saved copy. Do not save sensitive text.", "Save local copy"))
            return;
        var operation = _session.SaveAsync();
        ApplyState();
        await operation;
        CompleteOptionOperation();
    }

    private async void load_Click(object? sender, EventArgs e)
    {
        if (_session is null || !_session.CanLoad ||
            !Confirm("Replace the current chat, draft, model and system prompt with the saved copy? Review loaded settings before sending.", "Load saved conversation"))
            return;
        var operation = _session.LoadAsync();
        ApplyState();
        await operation;
        CompleteOptionOperation();
    }

    private async void deleteSaved_Click(object? sender, EventArgs e)
    {
        if (_session is null || !_session.CanDeleteSaved ||
            !Confirm("Permanently remove the local saved copy? The current chat will not change.", "Delete saved copy"))
            return;
        var operation = _session.DeleteSavedAsync();
        ApplyState();
        await operation;
        CompleteOptionOperation();
    }

    private bool Confirm(string text, string title) =>
        MessageBox.Show(this, text, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    private bool CompleteOptionOperation()
    {
        if (IsDisposed || Disposing || _session is null)
            return false;
        if (_session.IsClosing)
        {
            Close();
            return false;
        }
        RenderConversation();
        ApplyState();
        return true;
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (_session is not null)
            txtMessage.Focus();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (e.Cancel || _session is null)
            return;

        _session.BeginClose();
        // Normal close waits asynchronously for cancellation to unwind before Program disposes the client.
        // Never prevent Windows shutdown.
        if (_session.IsBusy && e.CloseReason != CloseReason.WindowsShutDown &&
            e.CloseReason != CloseReason.TaskManagerClosing)
        {
            e.Cancel = true;
            ApplyState();
        }
    }

    private void ApplyState()
    {
        if (_session is null)
            return;

        if (txtMessage.Text != _session.Draft)
        {
            _syncingDraft = true;
            try { txtMessage.Text = _session.Draft; }
            finally { _syncingDraft = false; }
        }

        txtMessage.ReadOnly = _session.IsBusy || _session.IsClosing;
        btnSend.Enabled = _session.CanSend;
        btnCancel.Enabled = _session.CanCancel;
        btnClear.Enabled = _session.CanClear;
        btnOptions.Enabled = !_session.IsBusy && !_session.IsClosing;
        settingsItem.Enabled = _session.CanConfigure;
        saveItem.Enabled = _session.CanSave;
        loadItem.Enabled = _session.CanLoad;
        deleteSavedItem.Enabled = _session.CanDeleteSaved;
        lblModel.Text = $"Model: {_session.Model} | localhost:11434 | Prompt: {(_session.SystemPrompt is null ? "default" : "custom")}";
        lblCharacterCount.Text = $"{_session.Draft.Length:N0} / {MessageValidator.MaxUserMessageLength:N0}";
        lblStatus.Text = _session.StatusText;
        lblStatus.ForeColor = _session.StatusKind switch
        {
            ChatStatusKind.Success => Color.FromArgb(0, 104, 79),
            ChatStatusKind.Warning => Color.FromArgb(146, 74, 0),
            ChatStatusKind.Error => Color.FromArgb(165, 35, 35),
            _ => Color.FromArgb(54, 70, 87)
        };
        progressResponse.Visible = _session.IsBusy;
        progressResponse.MarqueeAnimationSpeed = _session.IsBusy ? 30 : 0;
    }

    private void RenderConversation()
    {
        if (_session is null)
            return;

        transcript.SuspendLayout();
        try
        {
            transcript.Clear();
            if (_session.Messages.Count == 0 && _session.PendingText is null)
            {
                transcript.SelectionColor = Color.FromArgb(85, 100, 117);
                transcript.AppendText("Start a conversation\n\nType a message below. Earlier successful turns are included in follow-up requests.");
            }

            foreach (var message in _session.Messages)
                AppendMessage(message.Role, message.Content, pending: false);

            if (_session.PendingText is { } pending)
                AppendMessage(MessageRole.User, pending, pending: true);

            transcript.SelectionStart = transcript.TextLength;
            transcript.ScrollToCaret();
        }
        finally
        {
            transcript.ResumeLayout();
        }
    }

    private void AppendMessage(MessageRole role, string content, bool pending)
    {
        var label = role switch
        {
            MessageRole.User => pending ? "You · pending" : "You",
            MessageRole.Assistant => "Assistant",
            _ => "System"
        };

        using var headingFont = new Font(transcript.Font, FontStyle.Bold);
        transcript.SelectionStart = transcript.TextLength;
        transcript.SelectionFont = headingFont;
        transcript.SelectionColor = role == MessageRole.User
            ? Color.FromArgb(25, 86, 165)
            : Color.FromArgb(0, 112, 88);
        transcript.AppendText(label + "\n");
        transcript.SelectionFont = transcript.Font;
        transcript.SelectionColor = Color.FromArgb(30, 40, 54);
        transcript.AppendText(content + "\n\n");
    }
}
