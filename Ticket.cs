using System.Xml.Serialization;

namespace PRTracker;

public class Ticket
{
    public bool Unavailable { get; set; }   // soft-delete flag: hidden from the normal lists
    public string UserStoryUrl { get; set; } = "";
    public string TicketNumber { get; set; } = "";
    public string Description { get; set; } = "";
    public string TicketUrl { get; set; } = "";
    public string PrQaUrl { get; set; } = "";
    public DateTime? PrQaDate { get; set; }
    public string PrUatUrl { get; set; } = "";
    public DateTime? PrUatDate { get; set; }
    public DateTime? DeploymentDate { get; set; }
    public string SentToTest { get; set; } = "";
    public string Comments { get; set; } = "";

    [XmlIgnore]
    public bool HasUat => !string.IsNullOrWhiteSpace(PrUatUrl);
}
