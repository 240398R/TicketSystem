
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using TicketSystem.Data;
using TicketSystem.Models;

namespace TicketSystem.Pages;

public class ServiceRequestModel : PageModel
{
    private readonly TicketDbContext _db;

    public ServiceRequestModel(TicketDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    [Required(ErrorMessage = "Bitte Vornamen eingeben.")]
    public string FirstName { get; set; } = "";

    [BindProperty]
    [Required(ErrorMessage = "Bitte Nachnamen eingeben.")]
    public string LastName { get; set; } = "";

    [BindProperty]
    public string Username { get; set; } = "";

    [BindProperty]
    [Required(ErrorMessage = "Bitte E-Mail eingeben.")]
    [EmailAddress(ErrorMessage = "Bitte gültige E-Mail eingeben.")]
    public string Email { get; set; } = "";

    [BindProperty]
    [Required(ErrorMessage = "Bitte Personalnummer eingeben.")]
    public string EmployeeNumber { get; set; } = "";

    [BindProperty]
    public List<string> SmallItems { get; set; } = new();

    [BindProperty]
    public List<string> MobileItems { get; set; } = new();

    [BindProperty]
    public List<string> HardwareItems { get; set; } = new();

    [BindProperty]
    [Required(ErrorMessage = "Bitte Aktivität auswählen.")]
    public string Activity { get; set; } = "";

    [BindProperty]
    public string Note { get; set; } = "";

    [BindProperty]
    [Required(ErrorMessage = "Bitte Support-Abteilung auswählen.")]
    public string SupportDepartment { get; set; } = "";

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var userId))
        {
            return RedirectToPage("/Login");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var selectedItems = SmallItems
            .Concat(MobileItems)
            .Concat(HardwareItems)
            .Distinct()
            .ToList();

        var description =
            $"Username: {Username}\n" +
            $"Aktivität: {Activity}\n" +
            $"Ausgewählte Artikel: {string.Join(", ", selectedItems)}\n\n" +
            $"Notiz: {Note}";

        var ticket = new Ticket
        {
            UserId = userId,
            TicketType = "Service Request",
            Title = "IT SUPPORT - Standard Hardware",
            Description = description,
            Status = "Open",
            Priority = "Medium",
            FullName = $"{FirstName.Trim()} {LastName.Trim()}",
            EmployeeId = EmployeeNumber.Trim(),
            Department = SupportDepartment,
            Email = Email.Trim(),
            Category = "Standard Hardware",
            SelectedAssets = string.Join(", ", selectedItems),
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            _db.Tickets.Add(ticket);
            await _db.SaveChangesAsync();

            var activity = new TicketActivity
            {
                TicketId = ticket.Id,
                ActivityType = "Service Request",
                Description = "Service Request wurde erstellt.",
                PerformedBy = ticket.FullName,
                CreatedAt = DateTime.UtcNow
            };

            _db.TicketActivities.Add(activity);
            await _db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(
                string.Empty,
                "Die Anfrage konnte nicht gespeichert werden: " + ex.Message);

            return Page();
        }

        return RedirectToPage("/Index");
    }
}
