using HelpdeskTicketing.Data;
using HelpdeskTicketing.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelpdeskTicketing.Controllers;

[Authorize]
public class TicketsController(ApplicationDbContext context, UserManager<IdentityUser> userManager) : Controller
{
    private bool IsStaff => User.IsInRole("Technician") || User.IsInRole("Admin");
    // GET /Tickets – list my tickets
    public async Task<IActionResult> Index()
    {
        var userId = userManager.GetUserId(User);
        var tickets = await context.Tickets
            .Where(t => t.CreatedById == userId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
        return View(tickets);
    }

    // GET /Tickets/Create – show form
    public IActionResult Create() => View();

    // POST /Tickets/Create – save ticket
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,Description,Category,Priority")] Ticket ticket)
    {
        ModelState.Remove(nameof(Ticket.CreatedById));

        if (!ModelState.IsValid) return View(ticket);
        ticket.CreatedById = userManager.GetUserId(User)!;
        context.Tickets.Add(ticket);
        await context.SaveChangesAsync();          // saves first so the ticket gets an Id

        Log(ticket.Id, "Ticket created", null, ticket.Title);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET /Tickets/Details/5 – view one ticket with comments (owner, or any ticket for staff)
    public async Task<IActionResult> Details(int id)
    {
        var userId = userManager.GetUserId(User);

        var ticket = await context.Tickets
            .Include(t => t.Comments.OrderBy(c => c.CreatedAt))
            .FirstOrDefaultAsync(t => t.Id == id && (IsStaff || t.CreatedById == userId));
        if (ticket == null) return NotFound();

        // Hide internal notes from normal users
        if (!IsStaff) ticket.Comments = ticket.Comments.Where(c => !c.IsInternal).ToList();

        ViewBag.IsStaff = IsStaff;
        ViewBag.AssignedTo = ticket.AssignedToId == null
            ? "Unassigned"
            : (await userManager.FindByIdAsync(ticket.AssignedToId))?.Email;

        if (IsStaff)
        {
            ViewBag.History = await context.AuditLogs
                .Where(a => a.TicketId == id)
                .OrderByDescending(a => a.Timestamp)
                .ToListAsync();
        }    

        return View(ticket);
    }

    // GET /Tickets/Queue – all open tickets for technicians/admins, highest priority first
    [Authorize(Roles = "Technician,Admin")]
    public async Task<IActionResult> Queue()
    {
        var tickets = await context.Tickets
            .Where(t => t.Status != TicketStatus.Closed)
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.CreatedAt)
            .ToListAsync();
        return View(tickets);
    }

    // POST /Tickets/AssignToMe/5 – technician takes the ticket
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Technician,Admin")]
    public async Task<IActionResult> AssignToMe(int id)
    {
        var ticket = await context.Tickets.FindAsync(id);
        if (ticket == null) return NotFound();

        var oldAssignee = ticket.AssignedToId == null
            ? "Unassigned"
            : (await userManager.FindByIdAsync(ticket.AssignedToId))?.Email;

        ticket.AssignedToId = userManager.GetUserId(User);
        Log(id, "Assigned", oldAssignee, User.Identity!.Name);

        if (ticket.Status == TicketStatus.Open)
        {
            ticket.Status = TicketStatus.InProgress;
            Log(id, "Status changed", "Open", "InProgress");
        }

        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    // POST /Tickets/UpdateStatus/5 – change status, record when resolved
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Technician,Admin")]
    public async Task<IActionResult> UpdateStatus(int id, TicketStatus status)
    {
        var ticket = await context.Tickets.FindAsync(id);
        if (ticket == null) return NotFound();

        if (ticket.Status != status)
            Log(id, "Status changed", ticket.Status.ToString(), status.ToString());

        ticket.Status = status;
        ticket.ResolvedAt = status is TicketStatus.Resolved or TicketStatus.Closed
            ? ticket.ResolvedAt ?? DateTime.UtcNow
            : null;

        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    // POST /Tickets/AddComment/5 – owner or staff adds a comment
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(int id, string text, bool isInternal)
    {
        var userId = userManager.GetUserId(User);
        var ticket = await context.Tickets
            .FirstOrDefaultAsync(t => t.Id == id && (IsStaff || t.CreatedById == userId));
        if (ticket == null) return NotFound();

        if (!string.IsNullOrWhiteSpace(text))
        {
            context.Comments.Add(new Comment
            {
                TicketId = id,
                Text = text.Trim(),
                AuthorEmail = User.Identity!.Name!,
                IsInternal = IsStaff && isInternal   // users can't post internal notes
            });
            Log(id, IsStaff && isInternal ? "Internal note added" : "Comment added");
            await context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    // Records a change to a ticket (saved with the next SaveChangesAsync)
    private void Log(int ticketId, string action, string? oldValue = null, string? newValue = null) =>
        context.AuditLogs.Add(new AuditLog
        {
            TicketId = ticketId,
            Action = action,
            OldValue = oldValue,
            NewValue = newValue,
            PerformedBy = User.Identity!.Name!
        });
}