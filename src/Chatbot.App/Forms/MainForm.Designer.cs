namespace Chatbot.App.Forms;

partial class MainForm
{
    private RichTextBox transcript = null!;
    private TextBox txtMessage = null!;
    private Button btnSend = null!;
    private Button btnCancel = null!;
    private Button btnClear = null!;
    private Button btnOptions = null!;
    private ContextMenuStrip optionsMenu = null!;
    private ToolStripMenuItem settingsItem = null!;
    private ToolStripMenuItem saveItem = null!;
    private ToolStripMenuItem loadItem = null!;
    private ToolStripMenuItem deleteSavedItem = null!;
    private Label lblModel = null!;
    private Label lblStatus = null!;
    private Label lblCharacterCount = null!;
    private ProgressBar progressResponse = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            optionsMenu?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        var layout = new TableLayoutPanel();
        var header = new TableLayoutPanel();
        var heading = new Label();
        var transcriptFrame = new Panel();
        var composer = new TableLayoutPanel();
        var actions = new TableLayoutPanel();
        var composerFooter = new TableLayoutPanel();
        var keyboardHint = new Label();
        var statusBar = new TableLayoutPanel();

        transcript = new RichTextBox();
        txtMessage = new TextBox();
        btnSend = new Button();
        btnCancel = new Button();
        btnClear = new Button();
        btnOptions = new Button();
        optionsMenu = new ContextMenuStrip();
        settingsItem = new ToolStripMenuItem("Model and system prompt…", null, settings_Click);
        saveItem = new ToolStripMenuItem("Save local copy…", null, save_Click);
        loadItem = new ToolStripMenuItem("Load saved copy…", null, load_Click);
        deleteSavedItem = new ToolStripMenuItem("Delete saved copy…", null, deleteSaved_Click);
        optionsMenu.Items.AddRange(new ToolStripItem[] { settingsItem, new ToolStripSeparator(), saveItem, loadItem, deleteSavedItem });
        lblModel = new Label();
        lblStatus = new Label();
        lblCharacterCount = new Label();
        progressResponse = new ProgressBar();

        SuspendLayout();
        layout.SuspendLayout();
        header.SuspendLayout();
        transcriptFrame.SuspendLayout();
        composer.SuspendLayout();
        actions.SuspendLayout();
        composerFooter.SuspendLayout();
        statusBar.SuspendLayout();

        var pageColor = Color.FromArgb(245, 247, 250);
        var primary = Color.FromArgb(26, 89, 164);
        var dark = Color.FromArgb(23, 38, 55);
        var muted = Color.FromArgb(81, 97, 116);

        layout.Dock = DockStyle.Fill;
        layout.BackColor = pageColor;
        layout.Padding = new Padding(24, 19, 24, 16);
        layout.ColumnCount = 1;
        layout.RowCount = 4;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 138F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));

        header.Dock = DockStyle.Fill;
        header.Margin = new Padding(0, 0, 0, 12);
        header.ColumnCount = 3;
        header.RowCount = 2;
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 164F));
        header.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
        header.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));

        heading.Dock = DockStyle.Fill;
        heading.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        heading.ForeColor = dark;
        heading.Margin = Padding.Empty;
        heading.Text = "AI Chatbot";
        heading.TextAlign = ContentAlignment.MiddleLeft;

        lblModel.Dock = DockStyle.Fill;
        lblModel.ForeColor = muted;
        lblModel.Margin = Padding.Empty;
        lblModel.Text = "Local Ollama model";
        lblModel.TextAlign = ContentAlignment.MiddleLeft;
        lblModel.AutoEllipsis = true;

        btnClear.Text = "Clear conversation";
        btnClear.AccessibleName = "Clear conversation";
        btnClear.Dock = DockStyle.Fill;
        btnClear.Margin = new Padding(10, 12, 0, 12);
        btnClear.BackColor = Color.White;
        btnClear.ForeColor = dark;
        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.FlatAppearance.BorderColor = Color.FromArgb(190, 202, 214);
        btnClear.Enabled = false;
        btnClear.TabIndex = 3;
        btnClear.Click += btnClear_Click;

        header.Controls.Add(heading, 0, 0);
        header.Controls.Add(lblModel, 0, 1);
        btnOptions.Text = "Options";
        btnOptions.AccessibleName = "Conversation options";
        btnOptions.Dock = DockStyle.Fill;
        btnOptions.Margin = new Padding(6, 12, 0, 12);
        btnOptions.BackColor = Color.White;
        btnOptions.ForeColor = dark;
        btnOptions.FlatStyle = FlatStyle.Flat;
        btnOptions.FlatAppearance.BorderColor = Color.FromArgb(190, 202, 214);
        btnOptions.Enabled = false;
        btnOptions.TabIndex = 2;
        btnOptions.Click += btnOptions_Click;

        header.Controls.Add(btnOptions, 1, 0);
        header.SetRowSpan(btnOptions, 2);
        header.Controls.Add(btnClear, 2, 0);
        header.SetRowSpan(btnClear, 2);

        transcriptFrame.Dock = DockStyle.Fill;
        transcriptFrame.Margin = new Padding(0, 0, 0, 14);
        transcriptFrame.Padding = new Padding(18);
        transcriptFrame.BackColor = Color.White;
        transcriptFrame.BorderStyle = BorderStyle.FixedSingle;

        transcript.Dock = DockStyle.Fill;
        transcript.Name = "transcript";
        transcript.AccessibleName = "Conversation history";
        transcript.Font = new Font("Segoe UI", 11F);
        transcript.BackColor = Color.White;
        transcript.ForeColor = dark;
        transcript.BorderStyle = BorderStyle.None;
        transcript.ReadOnly = true;
        transcript.DetectUrls = false;
        transcript.WordWrap = true;
        transcript.ScrollBars = RichTextBoxScrollBars.Vertical;
        transcript.TabIndex = 0;
        transcriptFrame.Controls.Add(transcript);

        composer.Dock = DockStyle.Fill;
        composer.Margin = Padding.Empty;
        composer.ColumnCount = 2;
        composer.RowCount = 2;
        composer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        composer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 124F));
        composer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        composer.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));

        txtMessage.Dock = DockStyle.Fill;
        txtMessage.Name = "txtMessage";
        txtMessage.AccessibleName = "Your message";
        txtMessage.PlaceholderText = "Type your message…";
        txtMessage.Multiline = true;
        txtMessage.AcceptsReturn = true;
        txtMessage.WordWrap = true;
        txtMessage.ScrollBars = ScrollBars.Vertical;
        txtMessage.MaxLength = Chatbot.Core.MessageValidator.MaxUserMessageLength;
        txtMessage.BackColor = Color.White;
        txtMessage.ForeColor = dark;
        txtMessage.Font = new Font("Segoe UI", 11F);
        txtMessage.Margin = new Padding(0, 0, 10, 0);
        txtMessage.TabIndex = 0;
        txtMessage.TextChanged += txtMessage_TextChanged;
        txtMessage.KeyDown += txtMessage_KeyDown;

        actions.Dock = DockStyle.Fill;
        actions.Margin = Padding.Empty;
        actions.ColumnCount = 1;
        actions.RowCount = 2;
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        actions.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
        actions.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));

        btnSend.Text = "Send";
        btnSend.AccessibleName = "Send message";
        btnSend.Dock = DockStyle.Fill;
        btnSend.Margin = new Padding(0, 0, 0, 6);
        btnSend.BackColor = primary;
        btnSend.ForeColor = Color.White;
        btnSend.FlatStyle = FlatStyle.Flat;
        btnSend.FlatAppearance.BorderSize = 0;
        btnSend.Enabled = false;
        btnSend.TabIndex = 0;
        btnSend.Click += btnSend_Click;

        btnCancel.Text = "Cancel";
        btnCancel.AccessibleName = "Cancel request";
        btnCancel.Dock = DockStyle.Fill;
        btnCancel.Margin = Padding.Empty;
        btnCancel.BackColor = Color.White;
        btnCancel.ForeColor = dark;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.FlatAppearance.BorderColor = Color.FromArgb(190, 202, 214);
        btnCancel.Enabled = false;
        btnCancel.TabIndex = 1;
        btnCancel.Click += btnCancel_Click;

        actions.Controls.Add(btnSend, 0, 0);
        actions.Controls.Add(btnCancel, 0, 1);

        composerFooter.Dock = DockStyle.Fill;
        composerFooter.Margin = Padding.Empty;
        composerFooter.ColumnCount = 2;
        composerFooter.RowCount = 1;
        composerFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        composerFooter.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        composerFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        keyboardHint.Dock = DockStyle.Fill;
        keyboardHint.ForeColor = muted;
        keyboardHint.Text = "Enter to send  •  Shift+Enter for a new line";
        keyboardHint.TextAlign = ContentAlignment.MiddleLeft;
        keyboardHint.AutoEllipsis = true;
        keyboardHint.Margin = Padding.Empty;

        lblCharacterCount.AutoSize = true;
        lblCharacterCount.Anchor = AnchorStyles.Right;
        lblCharacterCount.ForeColor = muted;
        lblCharacterCount.Text = "0 / 16,000";
        lblCharacterCount.Margin = Padding.Empty;
        composerFooter.Controls.Add(keyboardHint, 0, 0);
        composerFooter.Controls.Add(lblCharacterCount, 1, 0);

        composer.Controls.Add(txtMessage, 0, 0);
        composer.Controls.Add(actions, 1, 0);
        composer.Controls.Add(composerFooter, 0, 1);
        composer.SetColumnSpan(composerFooter, 2);

        statusBar.Dock = DockStyle.Fill;
        statusBar.Margin = new Padding(0, 7, 0, 0);
        statusBar.ColumnCount = 2;
        statusBar.RowCount = 1;
        statusBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        statusBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
        statusBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        lblStatus.Dock = DockStyle.Fill;
        lblStatus.ForeColor = muted;
        lblStatus.AccessibleName = "Request status";
        lblStatus.Text = "Ready to send.";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        lblStatus.Margin = Padding.Empty;

        progressResponse.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        progressResponse.Height = 8;
        progressResponse.Margin = new Padding(8, 0, 0, 0);
        progressResponse.Style = ProgressBarStyle.Marquee;
        progressResponse.MarqueeAnimationSpeed = 0;
        progressResponse.Visible = false;
        progressResponse.AccessibleName = "Waiting for model response";

        statusBar.Controls.Add(lblStatus, 0, 0);
        statusBar.Controls.Add(progressResponse, 1, 0);

        layout.Controls.Add(header, 0, 0);
        layout.Controls.Add(transcriptFrame, 0, 1);
        layout.Controls.Add(composer, 0, 2);
        layout.Controls.Add(statusBar, 0, 3);
        layout.TabIndex = 0;
        header.TabIndex = 3;
        transcriptFrame.TabIndex = 0;
        composer.TabIndex = 1;
        actions.TabIndex = 1;
        composerFooter.TabStop = false;
        statusBar.TabStop = false;

        AutoScaleMode = AutoScaleMode.Font;
        AutoScaleDimensions = new SizeF(7F, 15F);
        Font = new Font("Segoe UI", 9F);
        BackColor = pageColor;
        ClientSize = new Size(980, 680);
        MinimumSize = new Size(690, 520);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 — AI Chatbot";
        Controls.Add(layout);

        statusBar.ResumeLayout(false);
        composerFooter.ResumeLayout(false);
        composerFooter.PerformLayout();
        actions.ResumeLayout(false);
        composer.ResumeLayout(false);
        transcriptFrame.ResumeLayout(false);
        header.ResumeLayout(false);
        layout.ResumeLayout(false);
        ResumeLayout(false);
    }
}
