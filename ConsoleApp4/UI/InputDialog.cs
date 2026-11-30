namespace ConsoleApp4.UI;

public sealed class InputDialog : Form
{
    private readonly TextBox input = new() { Dock = DockStyle.Fill };
    private InputDialog(string title, string prompt, bool multiline, bool allowStop = false)
    {
        Text = title;
        Font = new Font("Segoe UI", 10);
        ClientSize = new Size(520, multiline ? 340 : 180);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = MinimizeBox = false;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), RowCount = 3, ColumnCount = 1 };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(new Label { Text = prompt, AutoSize = true, MaximumSize = new Size(470, 0), Margin = new Padding(0, 0, 0, 12) });
        input.Multiline = multiline;
        input.AcceptsReturn = multiline;
        input.ScrollBars = multiline ? ScrollBars.Vertical : ScrollBars.None;
        layout.Controls.Add(input);
        var buttons = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 12, 0, 0) };
        var ok = new Button { Text = "Продолжить", AutoSize = true };
        ok.Click += (_, _) =>
        {
            if (!multiline && string.IsNullOrWhiteSpace(input.Text))
            {
                MessageBox.Show(this, "Введите название.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult = DialogResult.OK;
        };
        var cancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, AutoSize = true };
        buttons.Controls.Add(ok);
        if (allowStop)
        {
            var stop = new Button { Text = "Стоп", AutoSize = true };
            stop.Click += (_, _) => DialogResult = DialogResult.Retry;
            buttons.Controls.Add(stop);
        }
        buttons.Controls.Add(cancel);
        layout.Controls.Add(buttons);
        Controls.Add(layout);
        if (!multiline) AcceptButton = ok;
        CancelButton = cancel;
        Shown += (_, _) => input.Focus();
    }
    public static string? Ask(IWin32Window owner, string title, string prompt, bool multiline = false)
    {
        using var dialog = new InputDialog(title, prompt, multiline);
        return dialog.ShowDialog(owner) == DialogResult.OK ? dialog.input.Text.Trim() : null;
    }

    public static (DialogResult Result, string Text) AskWizardStep(IWin32Window owner, string title, string prompt)
    {
        using var dialog = new InputDialog(title,
            prompt + "\nСтоп — сохранить введённое и завершить создание модели.", true, allowStop: true);
        var result = dialog.ShowDialog(owner);
        return (result, dialog.input.Text.Trim());
    }
}
