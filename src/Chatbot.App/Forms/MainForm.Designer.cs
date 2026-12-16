namespace Chatbot.App.Forms;

partial class MainForm
{
    private void InitializeComponent()
    {
        var layout = new TableLayoutPanel();
        var heading = new Label();
        var description = new Label();
        var status = new Label();

        SuspendLayout();
        layout.SuspendLayout();

        layout.Dock = DockStyle.Fill;
        layout.Padding = new Padding(32);
        layout.ColumnCount = 1;
        layout.RowCount = 3;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        heading.AutoSize = true;
        heading.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        heading.Text = "YMH219 — AI Chatbot";

        description.AutoSize = true;
        description.MaximumSize = new Size(560, 0);
        description.Margin = new Padding(3, 16, 3, 16);
        description.Text = "An educational LLM chatbot with conversation context, built in C# and Windows Forms.";

        status.AutoSize = true;
        status.Text = "Phase 02: project initialization — chat functionality is not implemented yet.";

        layout.Controls.Add(heading, 0, 0);
        layout.Controls.Add(description, 0, 1);
        layout.Controls.Add(status, 0, 2);

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 480);
        MinimumSize = new Size(600, 360);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 — AI Chatbot";
        Controls.Add(layout);

        layout.ResumeLayout(false);
        layout.PerformLayout();
        ResumeLayout(false);
    }
}
