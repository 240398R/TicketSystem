
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TicketSystem.Data;
using TicketSystem.Models;

namespace TicketSystem.Pages
{
    public class ActivitiesModel : PageModel
    {
        private readonly TicketDbContext _db;

        public ActivitiesModel(TicketDbContext db)
        {
            _db = db;
        }

        public List<TicketActivity> Activities { get; set; } = new();

        public async Task OnGetAsync()
        {
            Activities = await _db.TicketActivities
                .AsNoTracking()
                .Include(a => a.Ticket)
                .OrderByDescending(a => a.CreatedAt)
                .Take(100)
                .ToListAsync();
        }
    }
}
