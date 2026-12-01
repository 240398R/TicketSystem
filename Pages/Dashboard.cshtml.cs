using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TicketSystem.Data;
using TicketSystem.Models;

namespace TicketSystem.Pages;

public class DashboardModel : PageModel
{
    private readonly TicketDbContext _db;

    public DashboardModel(TicketDbContext db)
    {
        _db = db;
    }

    public int TotalTickets { get; set; }
    public int OpenTickets { get; set; }
    public int InProgressTickets { get; set; }
    public int ClosedTickets { get; set; }

    public int HighCount { get; set; }
    public int MediumCount { get; set; }
    public int LowCount { get; set; }

    public List<Ticket> RecentTickets { get; set; } = new();
    public List<TicketActivity> RecentActivities { get; set; } = new();

    public async Task OnGetAsync()
    {
        TotalTickets = await _db.Tickets.CountAsync();
        OpenTickets = await _db.Tickets.CountAsync(t => t.Status == "Open");
        InProgressTickets = await _db.Tickets.CountAsync(t => t.Status == "In Progress");
        ClosedTickets = await _db.Tickets.CountAsync(t => t.Status == "Closed");

        HighCount = await _db.Tickets.CountAsync(t => t.Priority == "High");
        MediumCount = await _db.Tickets.CountAsync(t => t.Priority == "Medium");
        LowCount = await _db.Tickets.CountAsync(t => t.Priority == "Low");

        RecentTickets = await _db.Tickets
            .AsNoTracking()
            .OrderByDescending(t => t.Id)
            .Take(6)
            .ToListAsync();

        RecentActivities = await _db.TicketActivities
            .AsNoTracking()
            .OrderByDescending(a => a.Id)
            .Take(5)
            .ToListAsync();
    }

    public int Percent(int count) =>
        TotalTickets == 0 ? 0 : (int)Math.Round(count * 100.0 / TotalTickets);

    public static string StatusClass(string? s) => s switch
    {
        "Open" => "badge-open",
        "In Progress" => "badge-progress",
        "Closed" => "badge-closed",
        _ => "badge-neutral"
    };

    public static string StatusText(string? s) => s switch
    {
        "Open" => "Offen",
        "In Progress" => "In Bearbeitung",
        "Closed" => "Geschlossen",
        _ => s ?? ""
    };

    public static string PriorityClass(string? p) => p switch
    {
        "High" => "badge-high",
        "Medium" => "badge-medium",
        "Low" => "badge-low",
        _ => "badge-neutral"
    };

    public static string PriorityText(string? p) => p switch
    {
        "High" => "Hoch",
        "Medium" => "Mittel",
        "Low" => "Niedrig",
        _ => p ?? ""
    };
}