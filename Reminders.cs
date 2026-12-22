namespace PRTracker;

/// <summary>
/// Weekly-old PR QA reminders: a ticket with a PR QA link, no PR UAT, a tester chosen in "Sent to test"
/// and a PR QA date 7+ days old gets an email through Outlook, but never twice within 3 days.
/// </summary>
public static class Reminders
{
    public const int DaysThreshold = 7;
    public const int CooldownDays = 3;   // no new reminder for a ticket within 3 days of the last one
    public const string OwnerEmail = "v-aleksey.ulitsky@telushealth.com";
    public const string SecondCcName = "Rehana Rafiq";

    public record Candidate(Ticket Ticket, Tester? Tester, int Days)
    {
        public bool CanSend => Tester != null && Tester.Email.Length > 0;
    }

    public static List<Candidate> FindDue()
    {
        var testers = TesterStore.Load();
        var today = DateTime.Today;
        return TicketStore.Load()
            .Where(t => !t.Unavailable && !t.HasUat && !string.IsNullOrWhiteSpace(t.PrQaUrl)
                        && t.PrQaDate.HasValue && !SentRecently(t, today)
                        && (today - t.PrQaDate.Value.Date).Days >= DaysThreshold)
            .Select(t => new Candidate(t,
                testers.FirstOrDefault(x => x.Name.Equals(t.SentToTest, StringComparison.OrdinalIgnoreCase)),
                (today - t.PrQaDate!.Value.Date).Days))
            .OrderByDescending(c => c.Days)
            .ToList();
    }

    public static bool SentRecently(Ticket t, DateTime today) =>
        t.ReminderSentDate.HasValue && (today - t.ReminderSentDate.Value.Date).Days < CooldownDays;

    /// <summary>CC list: the owner plus the second person's email (when it is known).</summary>
    public static List<string> CcList(string to)
    {
        var cc = new List<string> { OwnerEmail };
        var second = TesterStore.Load().FirstOrDefault(t => t.Name.Equals(SecondCcName, StringComparison.OrdinalIgnoreCase));
        if (second != null && second.Email.Length > 0) cc.Add(second.Email);
        return cc.Where(a => !a.Equals(to, StringComparison.OrdinalIgnoreCase))
                 .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    public static bool SecondCcKnown() =>
        TesterStore.Load().Any(t => t.Name.Equals(SecondCcName, StringComparison.OrdinalIgnoreCase) && t.Email.Length > 0);

    /// <summary>Sends one email per candidate through Outlook; marks each ticket as reminded.</summary>
    public static (int Sent, List<string> Errors) Send(IEnumerable<Candidate> items)
    {
        var errors = new List<string>();
        int sent = 0;
        var sentNumbers = new List<string>();

        var type = Type.GetTypeFromProgID("Outlook.Application");
        if (type == null) return (0, new List<string> { "Outlook is not installed on this computer." });

        dynamic outlook;
        try { outlook = Activator.CreateInstance(type)!; }
        catch (Exception ex) { return (0, new List<string> { "Cannot start Outlook: " + ex.Message }); }

        var fresh = TicketStore.Load();
        bool Recent(Candidate c) => fresh.Any(t => t.TicketNumber.Equals(c.Ticket.TicketNumber, StringComparison.OrdinalIgnoreCase)
                                                  && SentRecently(t, DateTime.Today));

        foreach (var c in items.Where(c => c.CanSend && !Recent(c)))
        {
            try
            {
                string to = c.Tester!.Email;
                dynamic mail = outlook.CreateItem(0);   // 0 = olMailItem
                mail.To = to;
                mail.CC = string.Join("; ", CcList(to));
                mail.Subject = $"Reminder: PR QA for ticket {c.Ticket.TicketNumber} is {c.Days} days old";
                mail.Body = BuildBody(c);
                mail.Send();
                sent++;
                sentNumbers.Add(c.Ticket.TicketNumber);
            }
            catch (Exception ex) { errors.Add($"{c.Ticket.TicketNumber}: {ex.Message}"); }
        }

        if (sentNumbers.Count > 0)
        {
            var all = TicketStore.Load();
            foreach (var t in all.Where(t => sentNumbers.Contains(t.TicketNumber, StringComparer.OrdinalIgnoreCase)))
                t.ReminderSentDate = DateTime.Today;
            TicketStore.SaveAll(all);
        }
        return (sent, errors);
    }

    private static string BuildBody(Candidate c)
    {
        var t = c.Ticket;
        var lines = new List<string>
        {
            $"Hi {c.Tester!.Name},",
            "",
            $"The PR QA for ticket {t.TicketNumber} was created on {t.PrQaDate:yyyy-MM-dd} ({c.Days} days ago) and has not gone to UAT yet.",
            "",
            $"Description: {t.Description}",
        };
        if (t.TicketUrl.Length > 0) lines.Add($"Ticket: {t.TicketUrl}");
        lines.Add($"PR QA: {t.PrQaUrl}");
        if (t.Comments.Length > 0) { lines.Add(""); lines.Add($"Comments: {t.Comments}"); }
        lines.Add("");
        lines.Add("Please check the status. This is an automatic reminder from PR Tracker.");
        return string.Join("\r\n", lines);
    }
}
