using System.Diagnostics;

namespace PRTracker;

public class TicketListForm : Form
{
    private readonly ListFilter _filter;
    private readonly DataGridView grid = new();
    private List<Ticket> _rows = new();

    public TicketListForm(ListFilter filter)
    {
        _filter = filter;
        Text = filter switch
        {
            ListFilter.Unavailable => "List of Unavailable Tickets",
            ListFilter.NoPr => "List of Tickets - No PR Yet",
            ListFilter.MissingTester => "List of Tickets - Missing Testers",
            _ => "List of Tickets"
        };
        Icon = AppIcon.Value;
        ClientSize = new Size(960, 480);
        StartPosition = FormStartPosition.CenterScreen;

        grid.Dock = DockStyle.Fill;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNumber", HeaderText = "Ticket Number", FillWeight = 14 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDesc", HeaderText = "Description", FillWeight = 40 });
        grid.Columns.Add(new DataGridViewLinkColumn { Name = "colQa", HeaderText = "PR QA", FillWeight = 8, TrackVisitedState = false });
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "colQaDate", HeaderText = "Date", FillWeight = 12 });
        grid.Columns.Add(new DataGridViewLinkColumn { Name = "colUat", HeaderText = "PR UAT", FillWeight = 8, TrackVisitedState = false });
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "colUatDate", HeaderText = "Date", FillWeight = 12 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDeploy", HeaderText = "Deployment", FillWeight = 12 });
        grid.Columns.Add(new DataGridViewButtonColumn { Name = "colDetails", HeaderText = "", Text = "Details", UseColumnTextForButtonValue = true, FillWeight = 9 });
        grid.Columns.Add(new DataGridViewButtonColumn { Name = "colEdit", HeaderText = "", Text = "Edit", UseColumnTextForButtonValue = true, FillWeight = 8 });
        grid.Columns.Add(new DataGridViewButtonColumn { Name = "colToggle", HeaderText = "", Text = filter == ListFilter.Unavailable ? "Available" : "Unavailable", UseColumnTextForButtonValue = true, FillWeight = 10 });
        grid.CellContentClick += Grid_CellContentClick;

        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 46 };
        var home = new Button { Text = "Home", Size = new Size(100, 30), Location = new Point(10, 8) };
        home.Click += (_, _) => Close();
        bottom.Controls.Add(home);

        Controls.Add(grid);
        Controls.Add(bottom);
        Reload();
    }

    private void Reload()
    {
        var today = DateTime.Today;
        var cutoff = today.AddDays(-7);
        IEnumerable<Ticket> q = TicketStore.Load();
        // Unavailable tickets only appear in the "Unavailable" view.
        q = q.Where(t => t.Unavailable == (_filter == ListFilter.Unavailable));
        q = _filter switch
        {
            // last 7 days, no PR UAT
            ListFilter.LastWeek => q.Where(t => !t.HasUat && t.PrQaDate.HasValue && t.PrQaDate.Value.Date >= cutoff),
            // PR QA older than 7 days, no PR UAT
            ListFilter.OlderThanLastWeek => q.Where(t => !t.HasUat && t.PrQaDate.HasValue && t.PrQaDate.Value.Date < cutoff),
            // neither a PR QA nor a PR UAT link yet
            ListFilter.NoPr => q.Where(t => string.IsNullOrWhiteSpace(t.PrQaUrl) && !t.HasUat),
            // a PR QA exists but "Sent to test" was never filled in
            ListFilter.MissingTester => q.Where(t => !string.IsNullOrWhiteSpace(t.PrQaUrl) && string.IsNullOrWhiteSpace(t.SentToTest)),
            _ => q
        };
        _rows = q.OrderByDescending(t => t.PrQaDate ?? DateTime.MinValue).ThenByDescending(t => t.TicketNumber).ToList();

        grid.Rows.Clear();
        foreach (var t in _rows)
        {
            string desc = t.Description.Length > 40 ? t.Description[..40] + "..." : t.Description;
            int i = grid.Rows.Add(
                t.TicketNumber,
                desc,
                string.IsNullOrWhiteSpace(t.PrQaUrl) ? "" : "QA",
                string.IsNullOrWhiteSpace(t.PrQaUrl) ? "" : t.PrQaDate?.ToShortDateString() ?? "",
                t.HasUat ? "UAT" : "",
                t.HasUat ? t.PrUatDate?.ToShortDateString() ?? "" : "",
                t.DeploymentDate?.ToShortDateString() ?? "",
                "",
                "", "");
            grid.Rows[i].Tag = t;
        }
    }

    private void Grid_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || grid.Rows[e.RowIndex].Tag is not Ticket t) return;
        switch (grid.Columns[e.ColumnIndex].Name)
        {
            case "colQa": Open(t.PrQaUrl); break;
            case "colUat": Open(t.PrUatUrl); break;
            case "colDetails":
                using (var d = new TicketDetailsForm(t)) d.ShowDialog(this);
                break;
            case "colEdit":
                using (var f = new EditTicketForm(t))
                    if (f.ShowDialog(this) == DialogResult.OK) Reload();
                break;
            case "colToggle":
                // Soft delete / restore: flips the Unavailable flag, the ticket stays in the XML.
                TicketStore.SetUnavailable(t.TicketNumber, _filter != ListFilter.Unavailable);
                Reload();
                break;
        }
    }

    private static void Open(string url)
    {
        if (string.IsNullOrWhiteSpace(url)) return;
        try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Cannot open link"); }
    }
}
