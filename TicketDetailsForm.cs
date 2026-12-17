using System.Diagnostics;

namespace PRTracker;

/// <summary>Read-only view of a ticket; every URL is a clickable link.</summary>
public class TicketDetailsForm : Form
{
    public TicketDetailsForm(Ticket t)
    {
        Text = "Ticket Details"; Icon = AppIcon.Value;
        ClientSize = new Size(640, 436);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;

        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 9, Padding = new Padding(12)
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300));
        for (int i = 0; i < 7; i++) grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));   // comments
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(grid);

        // Row 0: User Story URL
        grid.Controls.Add(Lbl("User Story URL"), 0, 0);
        AddSpan(grid, Link(t.UserStoryUrl, "Go to User Story"), 1, 0);

        // Row 1: Ticket Number (read-only) + Description (read-only)
        grid.Controls.Add(Lbl("Ticket Number"), 0, 1);
        grid.Controls.Add(Value(t.TicketNumber), 1, 1);
        grid.Controls.Add(Lbl("Description"), 2, 1);
        var desc = new Label { Text = t.Description, AutoEllipsis = true, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(3, 0, 3, 0) };
        grid.Controls.Add(desc, 3, 1);

        // Row 2: Ticket URL
        grid.Controls.Add(Lbl("Ticket URL"), 0, 2);
        AddSpan(grid, Link(t.TicketUrl, "Go to Ticket"), 1, 2);

        // Row 3: PR QA + Date
        grid.Controls.Add(Lbl("PR QA"), 0, 3);
        grid.Controls.Add(Link(t.PrQaUrl, "Go to PR QA"), 1, 3);
        grid.Controls.Add(Lbl("Date"), 2, 3);
        grid.Controls.Add(Value(t.PrQaDate?.ToShortDateString() ?? ""), 3, 3);

        // Row 4: PR UAT + Date
        grid.Controls.Add(Lbl("PR UAT"), 0, 4);
        grid.Controls.Add(Link(t.PrUatUrl, "Go to PR UAT"), 1, 4);
        grid.Controls.Add(Lbl("Date"), 2, 4);
        grid.Controls.Add(Value(t.PrUatDate?.ToShortDateString() ?? ""), 3, 4);

        // Row 5: Deployment date (two labels)
        grid.Controls.Add(Lbl("Deployment date"), 0, 5);
        grid.Controls.Add(Value(t.DeploymentDate?.ToShortDateString() ?? ""), 1, 5);

        // Row 6: Sent to test (two labels)
        grid.Controls.Add(Lbl("Sent to test"), 0, 6);
        grid.Controls.Add(Value(t.SentToTest), 1, 6);

        // Row 7: Comments (read-only, scrollable)
        var lblComments = Lbl("Comments");
        lblComments.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblComments.Margin = new Padding(3, 8, 8, 3);
        var comments = new TextBox
        {
            Text = t.Comments, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical,
            BackColor = SystemColors.Control, ForeColor = SystemColors.ControlText, BorderStyle = BorderStyle.FixedSingle, TabStop = false,   // grey = clearly not editable
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
        };
        grid.Controls.Add(lblComments, 0, 7);
        AddSpan(grid, comments, 1, 7);

        // Row 8: centered Close
        var close = new Button { Text = "Close", DialogResult = DialogResult.Cancel, Size = new Size(90, 30), Anchor = AnchorStyles.None };
        grid.Controls.Add(close, 0, 8); grid.SetColumnSpan(close, 4);
        CancelButton = close;
    }

    private static void AddSpan(TableLayoutPanel g, Control c, int col, int row)
    {
        g.Controls.Add(c, col, row);
        g.SetColumnSpan(c, 3);
    }

    private static Label Lbl(string t) =>
        new() { Text = t, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 3, 8, 3), Font = new Font(Control.DefaultFont, FontStyle.Bold) };

    private static Label Value(string t) =>
        new() { Text = t, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 3, 8, 3) };

    private static LinkLabel Link(string url, string text)
    {
        var l = new LinkLabel
        {
            Text = string.IsNullOrWhiteSpace(url) ? "" : text, AutoSize = true, Anchor = AnchorStyles.Left,
            Margin = new Padding(3, 3, 8, 3), MaximumSize = new Size(480, 0)
        };
        if (string.IsNullOrWhiteSpace(url)) return l;
        l.LinkClicked += (_, _) =>
        {
            try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Cannot open link"); }
        };
        return l;
    }
}
