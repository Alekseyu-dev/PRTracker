namespace PRTracker;

public class EditTicketForm : Form
{
    private readonly TextBox txtUserStoryUrl = new() { Name = "txtUserStoryUrl", Anchor = AnchorStyles.Left | AnchorStyles.Right };
    private readonly ComboBox cmbSentToTest = new() { Name = "cmbSentToTest", DropDownStyle = ComboBoxStyle.DropDownList, Width = 200, Anchor = AnchorStyles.Left };
    private readonly TextBox txtComments = new() { Name = "txtComments", Multiline = true, ScrollBars = ScrollBars.Vertical, AcceptsReturn = true, Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
    private readonly TextBox txtTicketNumber = new() { Name = "txtTicketNumber", Width = 120, Anchor = AnchorStyles.Left };
    private readonly TextBox txtDescription = new() { Name = "txtDescription", Anchor = AnchorStyles.Left | AnchorStyles.Right };
    private readonly TextBox txtTicketUrl = new() { Name = "txtTicketUrl", Anchor = AnchorStyles.Left | AnchorStyles.Right };
    private readonly TextBox txtPR_QA = new() { Name = "txtPR_QA", Anchor = AnchorStyles.Left | AnchorStyles.Right };
    private readonly TextBox txtPR_UAT = new() { Name = "txtPR_UAT", Anchor = AnchorStyles.Left | AnchorStyles.Right };
    // ShowCheckBox lets the date be left empty (UAT is optional).
    private readonly DateTimePicker dtpQa = new() { Format = DateTimePickerFormat.Short, Width = 110, ShowCheckBox = true, Anchor = AnchorStyles.Left };
    private readonly DateTimePicker dtpUat = new() { Format = DateTimePickerFormat.Short, Width = 110, ShowCheckBox = true, Anchor = AnchorStyles.Left };
    private readonly DateTimePicker dtpDeploy = new() { Format = DateTimePickerFormat.Short, Width = 110, ShowCheckBox = true, Anchor = AnchorStyles.Left };

    private readonly string? _originalNumber;
    private readonly Ticket? _original;

    public EditTicketForm(Ticket? ticket)
    {
        _originalNumber = ticket?.TicketNumber;
        _original = ticket;
        AutoValidate = AutoValidate.EnableAllowFocusChange;
        txtTicketNumber.Validating += (_, _) => WarnIfTicketExists();
        cmbSentToTest.Items.Add("");              // blank = not sent yet
        cmbSentToTest.Items.AddRange(TesterStore.Names().ToArray<object>());
        Text = "Edit Ticket"; Icon = AppIcon.Value;
        ClientSize = new Size(640, 436);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;

        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 5, RowCount = 9, Padding = new Padding(12)
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));          // label
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));      // textbox
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));          // label 2
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));          // picker / textbox
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 0));
        for (int i = 0; i < 7; i++) grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));   // comments
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(grid);

        // Row 0: User Story URL
        grid.Controls.Add(Lbl("User Story URL"), 0, 0);
        grid.Controls.Add(txtUserStoryUrl, 1, 0); grid.SetColumnSpan(txtUserStoryUrl, 3);

        // Row 1: Ticket Number + Description
        // (Ticket number short box sits in col 1; description gets its own label/box in cols 2-3)
        grid.Controls.Add(Lbl("Ticket Number"), 0, 1);
        grid.Controls.Add(txtTicketNumber, 1, 1);
        grid.Controls.Add(Lbl("Description"), 2, 1);
        txtDescription.Width = 260; txtDescription.Anchor = AnchorStyles.Left;
        grid.Controls.Add(txtDescription, 3, 1);

        // Row 2: Ticket URL
        grid.Controls.Add(Lbl("Ticket URL"), 0, 2);
        grid.Controls.Add(txtTicketUrl, 1, 2); grid.SetColumnSpan(txtTicketUrl, 3);

        // Row 3: PR QA + Date
        grid.Controls.Add(Lbl("PR QA"), 0, 3);
        grid.Controls.Add(txtPR_QA, 1, 3);
        grid.Controls.Add(Lbl("Date"), 2, 3);
        grid.Controls.Add(dtpQa, 3, 3);

        // Row 4: PR UAT + Date
        grid.Controls.Add(Lbl("PR UAT"), 0, 4);
        grid.Controls.Add(txtPR_UAT, 1, 4);
        grid.Controls.Add(Lbl("Date"), 2, 4);
        grid.Controls.Add(dtpUat, 3, 4);

        // Row 5: Deployment date
        grid.Controls.Add(Lbl("Deployment date"), 0, 5);
        grid.Controls.Add(dtpDeploy, 1, 5);

        // Row 6: Sent to test
        grid.Controls.Add(Lbl("Sent to test"), 0, 6);
        grid.Controls.Add(cmbSentToTest, 1, 6);

        // Row 7: Comments (multi-line)
        var lblComments = Lbl("Comments");
        lblComments.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblComments.Margin = new Padding(3, 8, 8, 3);
        grid.Controls.Add(lblComments, 0, 7);
        grid.Controls.Add(txtComments, 1, 7); grid.SetColumnSpan(txtComments, 3);

        // Row 7: centered Cancel / Save
        var buttons = new FlowLayoutPanel { Anchor = AnchorStyles.None, AutoSize = true, WrapContents = false };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Size = new Size(90, 30), CausesValidation = false };
        var save = new Button { Text = "Save", Size = new Size(90, 30) };
        save.Click += (_, _) => Save();
        buttons.Controls.AddRange(new Control[] { cancel, save });
        if (ticket != null)   // only an existing ticket can be deleted
        {
            var delete = new Button
            {
                Text = "Delete completely", Size = new Size(130, 30), Margin = new Padding(40, 3, 3, 3),
                BackColor = Color.Firebrick, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, CausesValidation = false
            };
            delete.FlatAppearance.BorderColor = Color.DarkRed;
            delete.Click += (_, _) => DeleteCompletely();
            buttons.Controls.Add(delete);
        }
        grid.Controls.Add(buttons, 0, 8); grid.SetColumnSpan(buttons, 4);
        CancelButton = cancel;

        if (ticket != null)
        {
            txtUserStoryUrl.Text = ticket.UserStoryUrl;
            txtComments.Text = ticket.Comments;
            if (ticket.SentToTest.Length > 0 && !cmbSentToTest.Items.Contains(ticket.SentToTest)) cmbSentToTest.Items.Add(ticket.SentToTest);
            cmbSentToTest.SelectedItem = ticket.SentToTest;
            txtTicketNumber.Text = ticket.TicketNumber;
            txtDescription.Text = ticket.Description;
            txtTicketUrl.Text = ticket.TicketUrl;
            txtPR_QA.Text = ticket.PrQaUrl;
            txtPR_UAT.Text = ticket.PrUatUrl;
            SetDate(dtpQa, ticket.PrQaDate);
            SetDate(dtpUat, ticket.PrUatDate);
            SetDate(dtpDeploy, ticket.DeploymentDate);
        }
        else
        {
            SetDate(dtpQa, null);             // no PR yet = no date
            SetDate(dtpUat, null);
            SetDate(dtpDeploy, null);
            cmbSentToTest.SelectedIndex = 0;
        }
        WireAutoDates();   // after loading, so existing values are not overwritten
    }

    // Typing a PR link sets the PR creation date to today (the user can still change it).
    private void WireAutoDates()
    {
        txtPR_QA.TextChanged += (_, _) => { if (txtPR_QA.Text.Trim().Length > 0 && !dtpQa.Checked) SetDate(dtpQa, DateTime.Today); };
        txtPR_UAT.TextChanged += (_, _) => { if (txtPR_UAT.Text.Trim().Length > 0 && !dtpUat.Checked) SetDate(dtpUat, DateTime.Today); };
    }

    private void DeleteCompletely()
    {
        if (_originalNumber == null) return;
        var answer = MessageBox.Show(this,
            $"Delete ticket {_originalNumber} completely?\nThis cannot be undone.",
            "Delete completely", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes) return;
        TicketStore.Delete(_originalNumber);
        DialogResult = DialogResult.OK;   // lets the list refresh
        Close();
    }

    // Fires when the user leaves the Ticket Number box (i.e. after typing the full number).
    private void WarnIfTicketExists()
    {
        string n = txtTicketNumber.Text.Trim();
        if (n.Length == 0 || n.Equals(_originalNumber, StringComparison.OrdinalIgnoreCase)) return;
        var existing = TicketStore.Load().FirstOrDefault(t => t.TicketNumber.Equals(n, StringComparison.OrdinalIgnoreCase));
        // Deferred: this runs inside Validating, and the offer may close this form.
        if (existing != null) BeginInvoke(() => ShowDuplicateNumber(existing));
    }

    /// <summary>
    /// The number is taken. When creating a new ticket, offer to open the existing one in Edit mode
    /// (this form then closes). While editing another ticket, just warn, so its edits are not lost.
    /// </summary>
    private void ShowDuplicateNumber(Ticket existing)
    {
        if (_originalNumber != null)
        {
            MessageBox.Show(this, "This ticket already exists.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var answer = MessageBox.Show(this,
            $"Ticket {existing.TicketNumber} already exists.\nDo you want to open it?",
            "Duplicate", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;
        using (var f = new EditTicketForm(existing)) f.ShowDialog(this);
        DialogResult = DialogResult.OK;   // lets the list refresh
        Close();
    }

    private static Label Lbl(string t) =>
        new() { Text = t, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 3, 8, 3), Font = new Font(Control.DefaultFont, FontStyle.Bold) };

    private static void SetDate(DateTimePicker p, DateTime? d)
    {
        if (d.HasValue) { p.Value = d.Value; p.Checked = true; }
        else { p.Value = DateTime.Today; p.Checked = false; }
    }

    private void Save()
    {
        string number = txtTicketNumber.Text.Trim();
        if (number.Length == 0)
        {
            // PRs based on a release branch have no ticket: offer a generated "r-NNNN" number.
            var answer = MessageBox.Show(this,
                "Ticket Number is required.\nWould you like to generate a ticket number (r-NNNN, for a PR from a release branch)?",
                "Edit Ticket", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
            {
                txtTicketNumber.Focus();
                return;
            }
            number = TicketStore.NextReleaseNumber();
            txtTicketNumber.Text = number;
        }
        string qaUrl = txtPR_QA.Text.Trim();
        string uatUrl = txtPR_UAT.Text.Trim();

        // Compare against every other ticket (the one being edited is excluded).
        var others = TicketStore.Load()
            .Where(t => !t.TicketNumber.Equals(_originalNumber, StringComparison.OrdinalIgnoreCase))
            .ToList();

        static string Norm(string s) => s.Trim().TrimEnd('/');
        static bool Same(string a, string b) =>
            Norm(a).Length > 0 && Norm(a).Equals(Norm(b), StringComparison.OrdinalIgnoreCase);

        var dupNumber = others.FirstOrDefault(t => Same(number, t.TicketNumber));
        // A PR URL must be unique across all PR URLs (QA and UAT) of the other tickets.
        var dupQa = others.FirstOrDefault(t => Same(qaUrl, t.PrQaUrl) || Same(qaUrl, t.PrUatUrl));
        var dupUat = others.FirstOrDefault(t => Same(uatUrl, t.PrUatUrl) || Same(uatUrl, t.PrQaUrl));

        if (dupNumber != null) { ShowDuplicateNumber(dupNumber); return; }

        string? error =
            dupNumber != null ? $"Ticket {number} already exists." :
            dupQa != null ? $"This PR QA URL is already used by ticket {dupQa.TicketNumber}." :
            dupUat != null ? $"This PR UAT URL is already used by ticket {dupUat.TicketNumber}." :
            Same(qaUrl, uatUrl) ? "PR QA and PR UAT URLs must be different." :
            null;
        if (error != null)
        {
            MessageBox.Show(this, error, "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var ticket = new Ticket
        {
            UserStoryUrl = txtUserStoryUrl.Text.Trim(),
            TicketNumber = number,
            Description = txtDescription.Text.Trim(),
            TicketUrl = txtTicketUrl.Text.Trim(),
            PrQaUrl = qaUrl,
            PrQaDate = qaUrl.Length > 0 && dtpQa.Checked ? dtpQa.Value.Date : null,   // no PR - no date
            PrUatUrl = uatUrl,
            PrUatDate = uatUrl.Length > 0 && dtpUat.Checked ? dtpUat.Value.Date : null,
            DeploymentDate = dtpDeploy.Checked ? dtpDeploy.Value.Date : null,
            SentToTest = cmbSentToTest.SelectedItem as string ?? "",
            Comments = txtComments.Text.TrimEnd(),
            Unavailable = _original?.Unavailable ?? false,   // editing must not make a hidden ticket visible again
        };
        // A new PR QA date starts a new reminder cycle; otherwise keep what was already sent.
        ticket.ReminderSentDate = _original != null && _original.PrQaDate == ticket.PrQaDate ? _original.ReminderSentDate : null;
        TicketStore.Upsert(ticket, _originalNumber);
        DialogResult = DialogResult.OK;
        Close();
    }
}
