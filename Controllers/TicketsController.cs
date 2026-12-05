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
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET /Tickets/Details/5 – view one ticket (owner, or any ticket for staff)
    public async Task<IActionResult> Details(int id)
    {
        var userId = userManager.GetUserId(User);
        var isStaff = User.IsInRole("Technician") || User.IsInRole("Admin");

        var ticket = await context.Tickets
            .FirstOrDefaultAsync(t => t.Id == id && (isStaff || t.CreatedById == userId));
        if (ticket == null) return NotFound();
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
}