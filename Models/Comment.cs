using System.ComponentModel.DataAnnotations;

namespace HelpdeskTicketing.Models;

public class Comment
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public Ticket? Ticket { get; set; }

    [Required]
    public string Text { get; set; } = "";

    public string AuthorEmail { get; set; } = "";
    public bool IsInternal { get; set; }   // staff-only note
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}