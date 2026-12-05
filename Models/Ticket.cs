using System.ComponentModel.DataAnnotations;

namespace HelpdeskTicketing.Models;

public enum TicketStatus { Open, InProgress, Resolved, Closed }
public enum TicketPriority { Low, Medium, High, Critical }
public enum TicketCategory { Hardware, Software, Network, Access, Printing }

public class Ticket
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Title { get; set; } = "";

    [Required]
    public string Description { get; set; } = "";

    public TicketCategory Category { get; set; }
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
    public TicketStatus Status { get; set; } = TicketStatus.Open;

    public string CreatedById { get; set; } = "";
    public string? AssignedToId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAt { get; set; }

    public List<Comment> Comments { get; set; } = new();
}