namespace HelpdeskTicketing.Models;

public class DashboardViewModel
{
    public int OpenCount { get; set; }
    public int InProgressCount { get; set; }
    public int UnassignedCount { get; set; }
    public int ResolvedThisWeek { get; set; }
    public double? AvgResolutionHours { get; set; }
    public Dictionary<TicketPriority, int> OpenByPriority { get; set; } = new();
    public List<TechnicianStat> PerTechnician { get; set; } = new();
}

public class TechnicianStat
{
    public string Email { get; set; } = "";
    public int Active { get; set; }
    public int Resolved { get; set; }
}