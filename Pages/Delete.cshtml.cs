
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TicketSystem.Data;
using TicketSystem.Models;

namespace TicketSystem.Pages;

public class DeleteModel : PageModel
{
    private readonly TicketDbContext _db;

    public DeleteModel(TicketDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public Ticket Ticket { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var ticket = await _db.Tickets.FindAsync(id);

        if (ticket == null)
        {
            return NotFound();
        }

        Ticket = ticket;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var ticket = await _db.Tickets.FindAsync(id);

        if (ticket == null)
        {
            return NotFound();
        }

        _db.Tickets.Remove(ticket);
        await _db.SaveChangesAsync();

        return RedirectToPage("/Index");
    }
}
