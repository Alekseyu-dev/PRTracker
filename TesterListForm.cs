namespace PRTracker;

public class TesterListForm : Form
{
    private readonly DataGridView grid = new();

    public TesterListForm()
    {
        Text = "Testers"; Icon = AppIcon.Value;
        ClientSize = new Size(700, 380);
        StartPosition = FormStartPosition.CenterScreen;

        grid.Dock = DockStyle.Fill;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "Id", FillWeight = 8 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "colName", HeaderText = "Name", FillWeight = 30 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEmail", HeaderText = "Email", FillWeight = 42 });
        grid.Columns.Add(new DataGridViewButtonColumn { Name = "colEdit", HeaderText = "", Text = "Edit", UseColumnTextForButtonValue = true, FillWeight = 10 });
        grid.Columns.Add(new DataGridViewButtonColumn { Name = "colDelete", HeaderText = "", Text = "Delete", UseColumnTextForButtonValue = true, FillWeight = 10 });
        grid.CellContentClick += Grid_CellContentClick;

        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 46 };
        var home = new Button { Text = "Home", Size = new Size(100, 30), Location = new Point(10, 8) };
        home.Click += (_, _) => Close();
        var add = new Button { Text = "Add Tester", Size = new Size(110, 30), Location = new Point(120, 8) };
        add.Click += (_, _) => { using var f = new TesterEditForm(null); if (f.ShowDialog(this) == DialogResult.OK) Reload(); };
        bottom.Controls.AddRange(new Control[] { home, add });

        Controls.Add(grid);
        Controls.Add(bottom);
        Reload();
    }

    private void Reload()
    {
        grid.Rows.Clear();
        foreach (var t in TesterStore.Load())
        {
            int i = grid.Rows.Add(t.Id, t.Name, t.Email, "", "");
            grid.Rows[i].Tag = t;
        }
    }

    private void Grid_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || grid.Rows[e.RowIndex].Tag is not Tester t) return;
        switch (grid.Columns[e.ColumnIndex].Name)
        {
            case "colEdit":
                using (var f = new TesterEditForm(t))
                    if (f.ShowDialog(this) == DialogResult.OK) Reload();
                break;
            case "colDelete":
                int used = TesterStore.TicketsUsing(t.Name);
                string extra = used > 0 ? $"\n{used} ticket(s) have \"Sent to test\" set to this tester; they keep the name." : "";
                if (MessageBox.Show(this, $"Delete tester {t.Name}?{extra}", "Delete tester",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    TesterStore.Delete(t.Id);
                    Reload();
                }
                break;
        }
    }
}
