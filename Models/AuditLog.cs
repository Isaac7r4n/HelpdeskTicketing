namespace HelpdeskTicketing.Models;

public class AuditLog
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public string Action { get; set; } = "";     // e.g. "Status changed"
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public string PerformedBy { get; set; } = "";
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}