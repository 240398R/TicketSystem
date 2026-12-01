
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TicketSystem.Data;
using TicketSystem.Models;

namespace TicketSystem.Pages;

public class RegisterModel : PageModel
{
    private readonly TicketDbContext _db;
    private readonly PasswordHasher<AppUser> _passwordHasher = new();

    public RegisterModel(TicketDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    [Required(ErrorMessage = "Bitte geben Sie Ihren Vornamen ein.")]
    public string FirstName { get; set; } = "";

    [BindProperty]
    [Required(ErrorMessage = "Bitte geben Sie Ihren Nachnamen ein.")]
    public string LastName { get; set; } = "";

    [BindProperty]
    [Required(ErrorMessage = "Bitte geben Sie Ihre E-Mail-Adresse ein.")]
    [EmailAddress(ErrorMessage = "Bitte geben Sie eine gültige E-Mail-Adresse ein.")]
    public string Email { get; set; } = "";

    [BindProperty]
    [Required(ErrorMessage = "Bitte geben Sie ein Passwort ein.")]
    [MinLength(8, ErrorMessage = "Das Passwort muss mindestens 8 Zeichen haben.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [BindProperty]
    [Required(ErrorMessage = "Bitte bestätigen Sie Ihr Passwort.")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = "";

    public async Task<IActionResult> OnPostAsync()
    {
        FirstName = FirstName.Trim();
        LastName = LastName.Trim();
        Email = Email.Trim().ToLowerInvariant();

        if (Password != ConfirmPassword)
        {
            ModelState.AddModelError(
                nameof(ConfirmPassword),
                "Die Passwörter stimmen nicht überein.");
        }

        if (!ModelState.IsValid)
            return Page();

        var existingUser = await _db.Users.FirstOrDefaultAsync(
            u => u.Email.ToLower() == Email);

        if (existingUser != null)
        {
            ModelState.AddModelError(
                nameof(Email),
                "Diese E-Mail-Adresse ist bereits registriert.");
            return Page();
        }

        var user = new AppUser
        {
            FirstName = FirstName,
            LastName = LastName,
            Email = Email
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, Password);

        _db.Users.Add(user);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(
                nameof(Email),
                "Die Registrierung ist fehlgeschlagen. Bitte prüfen Sie Ihre Angaben.");
            return Page();
        }

        return RedirectToPage("/Login");
    }

    public void OnGet()
    {
    }
}
