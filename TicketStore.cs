using System.Xml.Serialization;

namespace PRTracker;

/// <summary>Loads/saves all tickets to Documents\PRTracker\tickets.xml.</summary>
public static class TicketStore
{
    // One fixed location shared by Debug/Release builds: Documents\PRTracker\tickets.xml
    public static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "PRTracker", "tickets.xml");

    private static readonly XmlSerializer Serializer =
        new(typeof(List<Ticket>), new XmlRootAttribute("Tickets"));

    public static List<Ticket> Load()
    {
        MigrateLegacyFile();
        if (!File.Exists(FilePath)) return new List<Ticket>();
        using var fs = File.OpenRead(FilePath);
        return (List<Ticket>?)Serializer.Deserialize(fs) ?? new List<Ticket>();
    }

    /// <summary>
    /// Safe save: write a temp file first, then swap it in. The previous version is kept as
    /// tickets.xml.bak, so a crash mid-save can never leave a half-written tickets.xml.
    /// </summary>
    public static void SaveAll(List<Ticket> tickets)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        string tmp = FilePath + ".tmp";
        using (var fs = File.Create(tmp))
            Serializer.Serialize(fs, tickets);

        if (File.Exists(FilePath))
            File.Replace(tmp, FilePath, FilePath + ".bak");
        else
            File.Move(tmp, FilePath);
    }

    /// <summary>Adds a ticket, or replaces the one with <paramref name="originalNumber"/>.</summary>
    public static void Upsert(Ticket ticket, string? originalNumber)
    {
        var all = Load();
        int idx = originalNumber == null ? -1 :
            all.FindIndex(t => t.TicketNumber.Equals(originalNumber, StringComparison.OrdinalIgnoreCase));
        if (idx >= 0) all[idx] = ticket; else all.Add(ticket);
        SaveAll(all);
    }

    public static void SetUnavailable(string ticketNumber, bool unavailable)
    {
        var all = Load();
        foreach (var t in all.Where(t => t.TicketNumber.Equals(ticketNumber, StringComparison.OrdinalIgnoreCase)))
            t.Unavailable = unavailable;
        SaveAll(all);
    }

    /// <summary>Next free generated number for release-branch PRs: r-0001, r-0002, ...</summary>
    public static string NextReleaseNumber()
    {
        int max = 0;
        foreach (var t in Load())   // includes unavailable tickets
        {
            var m = System.Text.RegularExpressions.Regex.Match(t.TicketNumber, @"^r-(\d+)$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (m.Success && int.TryParse(m.Groups[1].Value, out int n) && n > max) max = n;
        }
        return $"r-{max + 1:D4}";
    }

    /// <summary>Removes the ticket permanently.</summary>
    public static void Delete(string ticketNumber)
    {
        var all = Load();
        all.RemoveAll(t => t.TicketNumber.Equals(ticketNumber, StringComparison.OrdinalIgnoreCase));
        SaveAll(all);
    }

    /// <summary>One-time: if the shared file doesn't exist yet, adopt tickets.xml from next to the exe.</summary>
    private static void MigrateLegacyFile()
    {
        if (File.Exists(FilePath)) return;
        string legacy = Path.Combine(AppContext.BaseDirectory, "tickets.xml");
        if (!File.Exists(legacy)) return;
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        File.Copy(legacy, FilePath);
    }
}
