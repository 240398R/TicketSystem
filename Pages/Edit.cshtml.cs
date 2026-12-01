
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TicketSystem.Data;
using TicketSystem.Models;

namespace TicketSystem.Pages;

public class EditModel : PageModel
{
    private readonly TicketDbContext _db;

    public EditModel(TicketDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public Ticket Ticket { get; set; } = new();

    [BindProperty]
    public List<string> SelectedAssets { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var ticket = await _db.Tickets.FindAsync(id);

        if (ticket == null)
            return NotFound();

        Ticket = ticket;

        SelectedAssets = string.IsNullOrWhiteSpace(ticket.SelectedAssets)
            ? new List<string>()
            : ticket.SelectedAssets.Split(", ").ToList();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var ticket = await _db.Tickets.FindAsync(id);

        if (ticket == null)
            return NotFound();

        // Remember the original values.
        var oldStatus = ticket.Status;
        var oldPriority = ticket.Priority;

        // Remove validation errors for properties
        // that are not directly validated by this form.
        foreach (var key in new[]
        {
            "Ticket.FullName",
            "Ticket.EmployeeId",
            "Ticket.Department",
            "Ticket.Email",
            "Ticket.Category",
            "Ticket.IncidentDate",
            "Ticket.SelectedAssets",
            "Ticket.OtherAsset",
            "Ticket.UploadedFiles",
            "Ticket.CreatedAt",
            "Ticket.Status",
            "Ticket.Priority"
        })
        {
            ModelState.Remove(key);
        }

        if (!ModelState.IsValid)
        {
            Ticket.Id = id;

            SelectedAssets = SelectedAssets ?? new List<string>();

            return Page();
        }

        // Validate status.
        var allowedStatuses = new[]
        {
            "Open",
            "In Progress",
            "Closed"
        };

        var newStatus = allowedStatuses.Contains(Ticket.Status)
            ? Ticket.Status
            : oldStatus;

        // Validate priority.
        var newPriority = Ticket.Priority is "Low" or "Medium" or "High"
            ? Ticket.Priority
            : oldPriority;

        // Update ticket information.
        ticket.Title = Ticket.Title.Trim();
        ticket.Description = Ticket.Description.Trim();

        ticket.Status = newStatus;
        ticket.Priority = newPriority;

        ticket.FullName = Ticket.FullName;
        ticket.EmployeeId = Ticket.EmployeeId;
        ticket.Department = Ticket.Department;
        ticket.Email = Ticket.Email;
        ticket.Category = Ticket.Category;
        ticket.IncidentDate = Ticket.IncidentDate;

        ticket.SelectedAssets = string.Join(", ", SelectedAssets ?? new List<string>());

        ticket.OtherAsset = Ticket.OtherAsset ?? "";

        var performedBy = User.Identity?.Name ?? "System";
        var now = DateTime.UtcNow;

        // Record status changes.
        if (oldStatus != ticket.Status)
        {
            _db.TicketActivities.Add(new TicketActivity
            {
                TicketId = ticket.Id,
                ActivityType = "Status Changed",
                Description = $"Status changed from {oldStatus} to {ticket.Status}.",
                PerformedBy = performedBy,
                CreatedAt = now
            });
        }

        // Record priority changes.
        if (oldPriority != ticket.Priority)
        {
            _db.TicketActivities.Add(new TicketActivity
            {
                TicketId = ticket.Id,
                ActivityType = "Priority Changed",
                Description = $"Priority changed from {oldPriority} to {ticket.Priority}.",
                PerformedBy = performedBy,
                CreatedAt = now
            });
        }

        // Save ticket and activity records together.
        await _db.SaveChangesAsync();

        return RedirectToPage("/Index");
    }
}
