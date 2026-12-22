namespace PRTracker;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "PR Tracker"; Icon = AppIcon.Value;
        ClientSize = new Size(408, 350);   // +20%
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        BackColor = Color.FromArgb(212, 207, 197);   // neutral warm grey (stone), clearly not white

        // Two equal columns; every row is one or two buttons.
        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 6, Padding = new Padding(19)
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        // Button rows share the height equally (percent); only the separator row has a fixed height.
        foreach (var style in new[]
        {
            new RowStyle(SizeType.Percent, 20), new RowStyle(SizeType.Percent, 20), new RowStyle(SizeType.Percent, 20),
            new RowStyle(SizeType.Absolute, 22),
            new RowStyle(SizeType.Percent, 20), new RowStyle(SizeType.Percent, 20)
        })
            grid.RowStyles.Add(style);
        Controls.Add(grid);

        // Row 1
        grid.Controls.Add(MakeButton("Get Last Week", (_, _) => ShowList(ListFilter.LastWeek)), 0, 0);
        grid.Controls.Add(MakeButton("Get Older Last Week", (_, _) => ShowList(ListFilter.OlderThanLastWeek)), 1, 0);
        // Row 2
        grid.Controls.Add(MakeButton("Get Whole List", (_, _) => ShowList(ListFilter.All)), 0, 1);
        grid.Controls.Add(MakeButton("Get No PR Yet", (_, _) => ShowList(ListFilter.NoPr)), 1, 1);
        // Row 3: Get Unavailable (light grey) and Missing Testers
        var unavailable = MakeButton("Get Unavailable", (_, _) => ShowList(ListFilter.Unavailable), Color.Gainsboro);
        grid.Controls.Add(unavailable, 0, 2);
        grid.Controls.Add(MakeButton("Missing Testers", (_, _) => ShowList(ListFilter.MissingTester)), 1, 2);
        // Row 4: 3-D separator
        var separator = new Label
        {
            BorderStyle = BorderStyle.Fixed3D, Height = 2, AutoSize = false,
            Anchor = AnchorStyles.Left | AnchorStyles.Right, Margin = new Padding(3, 8, 3, 8)
        };
        grid.Controls.Add(separator, 0, 3); grid.SetColumnSpan(separator, 2);
        // Row 5: Create New (light blue) and Testers
        grid.Controls.Add(MakeButton("Create New", (_, _) => CreateNew(), Color.LightBlue), 0, 4);
        grid.Controls.Add(MakeButton("Testers", (_, _) => ShowTesters()), 1, 4);
        // Row 6: Send Reminders (salmon) and About
        grid.Controls.Add(MakeButton("Send Reminders", (_, _) => SendReminders(), Color.FromArgb(252, 166, 156)), 0, 5);
        grid.Controls.Add(MakeButton("About", (_, _) => { using var f = new AboutForm(); f.ShowDialog(this); }), 1, 5);
    }

    private static Button MakeButton(string text, EventHandler onClick, Color? back = null)
    {
        var b = new Button { Text = text, Dock = DockStyle.Fill, Margin = new Padding(4) };   // gap between buttons +20%
        b.BackColor = back ?? Color.FromArgb(238, 235, 229);   // plain buttons: lighter than the window
        b.UseVisualStyleBackColor = false;
        b.Click += onClick;
        return b;
    }

    private void CreateNew()
    {
        using var f = new EditTicketForm(null);
        f.ShowDialog(this);
    }

    private void ShowList(ListFilter filter)
    {
        Hide();
        var list = new TicketListForm(filter);
        list.FormClosed += (_, _) => Show();   // Home button / closing returns here
        list.Show();
    }

    private void ShowTesters()
    {
        Hide();
        var list = new TesterListForm();
        list.FormClosed += (_, _) => Show();
        list.Show();
    }

    /// <summary>Shows what would be sent, asks for confirmation, then sends through Outlook.</summary>
    private void SendReminders()
    {
        var due = Reminders.FindDue();
        if (due.Count == 0)
        {
            MessageBox.Show(this, $"No reminders are due.\n(PR QA date {Reminders.DaysThreshold}+ days old, no PR UAT, and no reminder in the last {Reminders.CooldownDays} days.)",
                "Send Reminders", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var sendable = due.Where(c => c.CanSend).ToList();
        var skipped = due.Where(c => !c.CanSend).ToList();

        var text = new System.Text.StringBuilder();
        if (sendable.Count > 0)
        {
            text.AppendLine($"{sendable.Count} email(s) will be sent through Outlook:");
            foreach (var c in sendable.Take(15))
                text.AppendLine($"  \u2022 {c.Ticket.TicketNumber} \u2192 {c.Tester!.Name} <{c.Tester.Email}>, {c.Days} days");
            if (sendable.Count > 15) text.AppendLine($"  \u2026 and {sendable.Count - 15} more");
            text.AppendLine($"CC: {Reminders.OwnerEmail}" + (Reminders.SecondCcKnown() ? $", {Reminders.SecondCcName}" : ""));
            if (!Reminders.SecondCcKnown())
                text.AppendLine($"(No email for {Reminders.SecondCcName} in Testers yet, so she is not copied.)");
        }
        if (skipped.Count > 0)
        {
            text.AppendLine();
            text.AppendLine($"Skipped, no tester or no tester email ({skipped.Count}):");
            foreach (var c in skipped.Take(10))
                text.AppendLine($"  \u2022 {c.Ticket.TicketNumber}" + (c.Tester == null ? " (no \"Sent to test\")" : $" ({c.Tester.Name}: no email)"));
        }

        if (sendable.Count == 0)
        {
            MessageBox.Show(this, text.ToString(), "Send Reminders", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        text.AppendLine();
        text.Append("Send them now?");
        if (MessageBox.Show(this, text.ToString(), "Send Reminders", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        Cursor = Cursors.WaitCursor;
        (int sent, List<string> errors) result;
        try { result = Reminders.Send(sendable); }
        finally { Cursor = Cursors.Default; }

        string msg = $"Sent: {result.sent}.";
        if (result.errors.Count > 0) msg += "\n\nProblems:\n" + string.Join("\n", result.errors);
        MessageBox.Show(this, msg, "Send Reminders", MessageBoxButtons.OK,
            result.errors.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
    }
}
