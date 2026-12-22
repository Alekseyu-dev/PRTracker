using System.Net.Mail;
using System.Xml.Serialization;

namespace PRTracker;

/// <summary>Loads/saves testers to Documents\PRTracker\testers.xml (same safe-save as tickets).</summary>
public static class TesterStore
{
    public static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "PRTracker", "testers.xml");

    private static readonly XmlSerializer Serializer =
        new(typeof(List<Tester>), new XmlRootAttribute("Testers"));

    // First run only: the testers that used to be hard-coded in the dropdown.
    private static readonly string[] SeedNames =
        { "Anshu Kohli", "Abhishek Kumar", "Animesh Kumar", "Rehana Rafiq", "Thi Ming Tuyen" };

    public static List<Tester> Load()
    {
        if (!File.Exists(FilePath))
        {
            var seed = SeedNames.Select((n, i) => new Tester { Id = i + 1, Name = n }).ToList();
            SaveAll(seed);
            return seed;
        }
        using var fs = File.OpenRead(FilePath);
        var list = (List<Tester>?)Serializer.Deserialize(fs) ?? new List<Tester>();
        return list.OrderBy(t => t.Id).ToList();
    }

    public static List<string> Names() => Load().Select(t => t.Name).ToList();

    public static void SaveAll(List<Tester> testers)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        string tmp = FilePath + ".tmp";
        using (var fs = File.Create(tmp))
            Serializer.Serialize(fs, testers);
        if (File.Exists(FilePath)) File.Replace(tmp, FilePath, FilePath + ".bak");
        else File.Move(tmp, FilePath);
    }

    /// <summary>Adds (Id == 0) or updates a tester. A renamed tester is renamed on their tickets too.</summary>
    public static void Save(Tester tester)
    {
        var all = Load();
        if (tester.Id == 0)
        {
            tester.Id = all.Count == 0 ? 1 : all.Max(t => t.Id) + 1;
            all.Add(tester);
        }
        else
        {
            int i = all.FindIndex(t => t.Id == tester.Id);
            if (i < 0) all.Add(tester);
            else
            {
                string oldName = all[i].Name;
                all[i] = tester;
                if (!oldName.Equals(tester.Name, StringComparison.Ordinal)) RenameOnTickets(oldName, tester.Name);
            }
        }
        SaveAll(all);
    }

    public static void Delete(int id)
    {
        var all = Load();
        all.RemoveAll(t => t.Id == id);
        SaveAll(all);
    }

    public static int TicketsUsing(string name) =>
        TicketStore.Load().Count(t => t.SentToTest.Equals(name, StringComparison.OrdinalIgnoreCase));

    public static bool NameTaken(string name, int exceptId) =>
        Load().Any(t => t.Id != exceptId && t.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    public static bool IsValidEmail(string email)
    {
        try { var a = new MailAddress(email); return a.Address == email; }
        catch { return false; }
    }

    private static void RenameOnTickets(string oldName, string newName)
    {
        var tickets = TicketStore.Load();
        bool changed = false;
        foreach (var t in tickets.Where(t => t.SentToTest.Equals(oldName, StringComparison.OrdinalIgnoreCase)))
        {
            t.SentToTest = newName;
            changed = true;
        }
        if (changed) TicketStore.SaveAll(tickets);
    }
}
