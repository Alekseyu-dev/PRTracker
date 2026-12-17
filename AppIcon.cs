using System.Drawing;

namespace PRTracker;

internal static class AppIcon
{
    public static readonly Icon? Value = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
}
