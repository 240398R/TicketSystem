
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TicketSystem.Data;

namespace TicketSystem.Pages;

public class ProfileModel : PageModel
{
    private readonly TicketDbContext _db;

    public ProfileModel(TicketDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    [Required(ErrorMessage = "Bitte geben Sie Ihren Vornamen ein.")]
    [MaxLength(100)]
    public string FirstName { get; set; } = "";

    [BindProperty]
    [Required(ErrorMessage = "Bitte geben Sie Ihren Nachnamen ein.")]
    [MaxLength(100)]
    public string LastName { get; set; } = "";

    [BindProperty]
    [Required(ErrorMessage = "Bitte geben Sie Ihre E-Mail-Adresse ein.")]
    [EmailAddress(ErrorMessage = "Bitte geben Sie eine gültige E-Mail-Adresse ein.")]
    [MaxLength(256)]
    public string Email { get; set; } = "";

    [BindProperty]
    [MaxLength(100)]
    public string? Username { get; set; }

    [BindProperty]
    [MaxLength(100)]
    public string? Department { get; set; }

    [BindProperty]
    [MaxLength(30)]
    public string? Telephone { get; set; }

    [BindProperty]
    [MaxLength(30)]
    public string? MobileTelephone { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await GetCurrentUserAsync();

        if (user == null)
            return NotFound();

        FirstName = user.FirstName;
        LastName = user.LastName;
        Email = user.Email;
        Username = user.Username;
        Department = user.Department;
        Telephone = user.Telephone;
        MobileTelephone = user.MobileTelephone;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var user = await GetCurrentUserAsync();

        if (user == null)
            return NotFound();

        FirstName = FirstName.Trim();
        LastName = LastName.Trim();
        Email = Email.Trim().ToLowerInvariant();

        var emailExists = await _db.Users.AnyAsync(
            u => u.Email.ToLower() == Email && u.Id != user.Id);

        if (emailExists)
        {
            ModelState.AddModelError(
                nameof(Email),
                "Diese E-Mail-Adresse wird bereits verwendet.");

            return Page();
        }

        user.FirstName = FirstName;
        user.LastName = LastName;
        user.Email = Email;
        user.Username = Username?.Trim();
        user.Department = Department?.Trim();
        user.Telephone = Telephone?.Trim();
        user.MobileTelephone = MobileTelephone?.Trim();

        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = "Ihr Profil wurde erfolgreich gespeichert.";

        return RedirectToPage();
    }

    private async Task<TicketSystem.Models.AppUser?> GetCurrentUserAsync()
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
            return null;

        return await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
    }
}
