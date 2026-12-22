using System.Diagnostics;

namespace PRTracker;

public class AboutForm : Form
{
    public const string Version = "1.0";
    public const string ContactEmail = "v-aleksey.ulitsky@telushealth.com";

    public AboutForm()
    {
        Text = "About PR Tracker"; Icon = AppIcon.Value;
        ClientSize = new Size(340, 640);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;

        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false,
            Padding = new Padding(20, 16, 20, 12)
        };
        Controls.Add(panel);

        var pic = new PictureBox
        {
            Size = new Size(300, 450), SizeMode = PictureBoxSizeMode.Zoom,
            BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(0, 0, 0, 12)
        };
        using (var s = typeof(AboutForm).Assembly.GetManifestResourceStream("about.jpg"))
        {
            if (s != null)
            {
                var ms = new MemoryStream();
                s.CopyTo(ms);
                pic.Image = Image.FromStream(ms);
            }
        }
        panel.Controls.Add(pic);

        panel.Controls.Add(new Label
        {
            Text = "PR Tracker", AutoSize = true, Font = new Font(Control.DefaultFont.FontFamily, 14f, FontStyle.Bold),
            Margin = new Padding(0, 0, 0, 2)
        });
        panel.Controls.Add(new Label { Text = $"Version {Version}", AutoSize = true, Margin = new Padding(0, 0, 0, 8) });

        var line = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0) };
        line.Controls.Add(new Label { Text = "Questions:", AutoSize = true, Margin = new Padding(0, 3, 6, 0) });
        var link = new LinkLabel { Text = ContactEmail, AutoSize = true, Margin = new Padding(0, 3, 0, 0) };
        link.LinkClicked += (_, _) =>
        {
            try { Process.Start(new ProcessStartInfo($"mailto:{ContactEmail}") { UseShellExecute = true }); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Cannot open mail"); }
        };
        line.Controls.Add(link);
        panel.Controls.Add(line);

        var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Size = new Size(90, 30), Margin = new Padding(0, 14, 0, 0) };
        panel.Controls.Add(ok);
        AcceptButton = ok; CancelButton = ok;
    }
}
