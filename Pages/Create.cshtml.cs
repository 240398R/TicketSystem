
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using TicketSystem.Data;
using TicketSystem.Models;
using System.Security.Claims;

namespace TicketSystem.Pages;

public class CreateModel : PageModel
{
    private readonly TicketDbContext _db;

    public CreateModel(TicketDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public Ticket Ticket { get; set; } = new();

    [BindProperty]
    [Required(ErrorMessage = "Bitte geben Sie Ihren Namen ein.")]
    [StringLength(100)]
    public string FullName { get; set; } = "";

    [BindProperty]
    [Required(ErrorMessage = "Bitte geben Sie Ihre Mitarbeiter-ID ein.")]
    [StringLength(50)]
    public string EmployeeId { get; set; } = "";

    [BindProperty]
    [Required(ErrorMessage = "Bitte wählen Sie eine Abteilung.")]
    public string Department { get; set; } = "";

    [BindProperty]
    [Required(ErrorMessage = "Bitte geben Sie Ihre E-Mail-Adresse ein.")]
    [EmailAddress(ErrorMessage = "Bitte geben Sie eine gültige E-Mail-Adresse ein.")]
    [StringLength(254)]
    public string Email { get; set; } = "";

    [BindProperty]
    [Required(ErrorMessage = "Bitte wählen Sie eine Kategorie.")]
    public string Category { get; set; } = "";

    [BindProperty]
    public DateTime? IncidentDate { get; set; }

    [BindProperty]
    public List<string> SelectedAssets { get; set; } = new();

    [BindProperty]
    [StringLength(200)]
    public string? OtherAsset { get; set; } 

    [BindProperty]
    public List<IFormFile> Attachments { get; set; } = new();

    public void OnGet()
    {
        Ticket.Priority = "Medium";
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var userId))
        {
            return RedirectToPage("/Login");
        }

        Ticket.UserId = userId;
        
        
        // Validate the priority.
        if (Ticket.Priority != "Low" &&
            Ticket.Priority != "Medium" &&
            Ticket.Priority != "High")
        {
            Ticket.Priority = "Medium";
        }

        // Remove validation errors for Ticket properties that are
        // collected separately by the form.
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
            "OtherAsset"
                })
        {
            ModelState.Remove(key);
        }
        ModelState.Remove(nameof(OtherAsset));
        ModelState.Remove("Ticket.OtherAsset");
        if (!ModelState.IsValid)
        {
            return Page();
        }

        Ticket.Title = Ticket.Title.Trim();
        Ticket.Description = Ticket.Description.Trim();

        Ticket.FullName = FullName.Trim();
        Ticket.EmployeeId = EmployeeId.Trim();
        Ticket.Department = Department;
        Ticket.Email = Email.Trim();
        Ticket.Category = Category;
        Ticket.IncidentDate = IncidentDate;
        Ticket.SelectedAssets = string.Join(", ", SelectedAssets);
        Ticket.OtherAsset = OtherAsset?.Trim() ?? "";

        Ticket.Status = "Open";
        Ticket.CreatedAt = DateTime.UtcNow;

        try
        {
            _db.Tickets.Add(Ticket);
            await _db.SaveChangesAsync();

        // Record the ticket creation in the activity history.
        var activity = new TicketActivity
        {
            TicketId = Ticket.Id,
            ActivityType = "Created",
            Description = "Ticket wurde erstellt.",
            PerformedBy = Ticket.FullName,
            CreatedAt = DateTime.UtcNow
        };

        _db.TicketActivities.Add(activity);
        await _db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(
                string.Empty,
                "The ticket could not be saved: " + ex.Message);
            return Page();
        }

        return RedirectToPage("/Index");
    }
}
