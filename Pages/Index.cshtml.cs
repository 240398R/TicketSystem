using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TicketSystem.Data;
using TicketSystem.Models;

namespace TicketSystem.Pages;

public class IndexModel : PageModel
{
    private readonly TicketDbContext _db;

    public IndexModel(TicketDbContext db)
    {
        _db = db;
    }

    public IList<Ticket> Tickets { get; set; } = new List<Ticket>();

    [BindProperty(SupportsGet = true)]
    public string SearchTerm { get; set; } = "";

    [BindProperty(SupportsGet = true)]
    public string StatusFilter { get; set; } = "";

    public async Task OnGetAsync()
    {
        Console.WriteLine("INDEX PAGE WAS REACHED!");
        Console.WriteLine($"INDEX AUTHENTICATED: {User.Identity?.IsAuthenticated}");

        var query = _db.Tickets.AsQueryable();

        if (!string.IsNullOrWhiteSpace(SearchTerm))
        {
            query = query.Where(t =>
                t.Title.Contains(SearchTerm) ||
                t.Description.Contains(SearchTerm));
        }

        if (!string.IsNullOrWhiteSpace(StatusFilter))
        {
            query = query.Where(t => t.Status == StatusFilter);
        }

        Tickets = await query
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }
}