namespace PRTracker;

public class TesterEditForm : Form
{
    private readonly TextBox txtName = new() { Name = "txtName", Anchor = AnchorStyles.Left | AnchorStyles.Right };
    private readonly TextBox txtEmail = new() { Name = "txtEmail", Anchor = AnchorStyles.Left | AnchorStyles.Right };
    private readonly Tester _tester;

    public TesterEditForm(Tester? tester)
    {
        _tester = tester ?? new Tester();
        Text = tester == null ? "Add Tester" : "Edit Tester"; Icon = AppIcon.Value;
        ClientSize = new Size(440, 170);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        AutoValidate = AutoValidate.EnableAllowFocusChange;

        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 4, Padding = new Padding(12) };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 3; i++) grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(grid);

        grid.Controls.Add(Lbl("Id"), 0, 0);
        grid.Controls.Add(new Label
        {
            Text = _tester.Id == 0 ? "(assigned on save)" : _tester.Id.ToString(),
            AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3)
        }, 1, 0);
        grid.Controls.Add(Lbl("Name"), 0, 1);
        grid.Controls.Add(txtName, 1, 1);
        grid.Controls.Add(Lbl("Email"), 0, 2);
        grid.Controls.Add(txtEmail, 1, 2);

        var buttons = new FlowLayoutPanel { Anchor = AnchorStyles.None, AutoSize = true, WrapContents = false };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Size = new Size(90, 30), CausesValidation = false };
        var save = new Button { Text = "Save", Size = new Size(90, 30) };
        save.Click += (_, _) => Save();
        buttons.Controls.AddRange(new Control[] { cancel, save });
        grid.Controls.Add(buttons, 0, 3); grid.SetColumnSpan(buttons, 2);
        CancelButton = cancel;

        txtName.Text = _tester.Name;
        txtEmail.Text = _tester.Email;
    }

    private static Label Lbl(string t) =>
        new() { Text = t, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 3, 12, 3), Font = new Font(Control.DefaultFont, FontStyle.Bold) };

    private void Save()
    {
        string name = txtName.Text.Trim();
        string email = txtEmail.Text.Trim();
        if (name.Length == 0) { Warn("Name is required.", txtName); return; }
        if (TesterStore.NameTaken(name, _tester.Id)) { Warn($"A tester named {name} already exists.", txtName); return; }
        if (email.Length > 0 && !TesterStore.IsValidEmail(email)) { Warn("Email is not valid.", txtEmail); return; }

        _tester.Name = name;
        _tester.Email = email;
        TesterStore.Save(_tester);
        DialogResult = DialogResult.OK;
        Close();
    }

    private void Warn(string msg, Control focus)
    {
        MessageBox.Show(this, msg, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        focus.Focus();
    }
}
