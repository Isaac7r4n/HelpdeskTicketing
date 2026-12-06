using HelpdeskTicketing.Data;
using HelpdeskTicketing.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelpdeskTicketing.Controllers;

[Authorize(Roles = "Technician,Admin")]
public class DashboardController(ApplicationDbContext context, UserManager<IdentityUser> userManager) : Controller
{
    // GET /Dashboard – summary stats for staff
    public async Task<IActionResult> Index()
    {
        var tickets = await context.Tickets.AsNoTracking().ToListAsync();
        var active = tickets.Where(t => t.Status is TicketStatus.Open or TicketStatus.InProgress).ToList();
        var resolved = tickets.Where(t => t.ResolvedAt != null).ToList();
        var weekAgo = DateTime.UtcNow.AddDays(-7);
        var technicians = await userManager.GetUsersInRoleAsync("Technician");

        var model = new DashboardViewModel
        {
            OpenCount = tickets.Count(t => t.Status == TicketStatus.Open),
            InProgressCount = tickets.Count(t => t.Status == TicketStatus.InProgress),
            UnassignedCount = active.Count(t => t.AssignedToId == null),
            ResolvedThisWeek = resolved.Count(t => t.ResolvedAt >= weekAgo),
            AvgResolutionHours = resolved.Any()
                ? resolved.Average(t => (t.ResolvedAt!.Value - t.CreatedAt).TotalHours)
                : null,
            OpenByPriority = Enum.GetValues<TicketPriority>()
                .ToDictionary(p => p, p => active.Count(t => t.Priority == p)),
            PerTechnician = technicians.Select(u => new TechnicianStat
            {
                Email = u.Email!,
                Active = active.Count(t => t.AssignedToId == u.Id),
                Resolved = resolved.Count(t => t.AssignedToId == u.Id)
            }).ToList()
        };

        return View(model);
    }
}