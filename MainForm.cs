namespace PRTracker;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "PR Tracker"; Icon = AppIcon.Value;
        ClientSize = new Size(320, 364);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(30, 20, 30, 20)
        };
        Controls.Add(panel);

        panel.Controls.Add(MakeButton("Create New", (_, _) => CreateNew()));
        panel.Controls.Add(MakeButton("Get Last Week", (_, _) => ShowList(ListFilter.LastWeek)));
        panel.Controls.Add(MakeButton("Get Older Last Week", (_, _) => ShowList(ListFilter.OlderThanLastWeek)));
        panel.Controls.Add(MakeButton("Get No PR Yet", (_, _) => ShowList(ListFilter.NoPr)));
        panel.Controls.Add(MakeButton("Get Whole List", (_, _) => ShowList(ListFilter.All)));
        panel.Controls.Add(MakeButton("Get Unavailable", (_, _) => ShowList(ListFilter.Unavailable)));
    }

    private static Button MakeButton(string text, EventHandler onClick)
    {
        var b = new Button { Text = text, Size = new Size(250, 40), Margin = new Padding(0, 0, 0, 12) };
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
}
