using Chatbot.Core;

namespace Chatbot.App.Forms;

/// <summary>Modal settings editor; the caller applies changes only after confirmation.</summary>
internal sealed class SettingsDialog : Form
{
    private readonly ComboBox _models = new();
    private readonly TextBox _prompt = new();

    public SettingsDialog(string currentModel, string? systemPrompt, ModelCatalogResult result)
    {
        Text = "Model and system prompt";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.Sizable;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        Font = new Font("Segoe UI", 10F);
        ClientSize = new Size(560, 380);
        MinimumSize = new Size(470, 340);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            ColumnCount = 1,
            RowCount = 6
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));

        var modelLabel = new Label { Text = "Model", Dock = DockStyle.Fill };
        _models.Dock = DockStyle.Fill;
        _models.DropDownStyle = ComboBoxStyle.DropDownList;
        _models.AccessibleName = "Model";
        _models.Items.Add(currentModel);
        foreach (var model in result.Models.Where(model => model != currentModel))
            _models.Items.Add(model);
        _models.SelectedIndex = 0;

        var information = new Label
        {
            Dock = DockStyle.Fill,
            Text = result.IsSuccess
                ? (result.Models.Contains(currentModel)
                    ? "Models reported by Ollama. Use downloaded models with cloud features disabled."
                    : "Current model is not in the supported list. Select a listed model or keep current settings.")
                : "Ollama model list unavailable. You can keep the current model and edit the prompt."
        };
        var promptLabel = new Label { Text = "System prompt (optional, up to 4,000 characters)", Dock = DockStyle.Fill };
        _prompt.Multiline = true;
        _prompt.ScrollBars = ScrollBars.Vertical;
        _prompt.WordWrap = true;
        _prompt.Dock = DockStyle.Fill;
        _prompt.MaxLength = ConversationArchive.MaxSystemPromptLength;
        _prompt.AccessibleName = "System prompt";
        _prompt.Text = systemPrompt ?? string.Empty;

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false
        };
        var apply = new Button { Text = "Apply", DialogResult = DialogResult.OK, AutoSize = true };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true };
        buttons.Controls.Add(apply);
        buttons.Controls.Add(cancel);
        AcceptButton = apply;
        CancelButton = cancel;

        layout.Controls.Add(modelLabel, 0, 0);
        layout.Controls.Add(_models, 0, 1);
        layout.Controls.Add(information, 0, 2);
        layout.Controls.Add(promptLabel, 0, 3);
        layout.Controls.Add(_prompt, 0, 4);
        layout.Controls.Add(buttons, 0, 5);
        Controls.Add(layout);
    }

    public string Model => (string)_models.SelectedItem!;
    public string? SystemPrompt => string.IsNullOrWhiteSpace(_prompt.Text) ? null : _prompt.Text;
}
