
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TicketSystem.Data;
using TicketSystem.Models;

namespace TicketSystem.Pages;

public class LoginModel : PageModel
{
    private readonly TicketDbContext _db;
    private readonly PasswordHasher<AppUser> _passwordHasher = new();

    public LoginModel(TicketDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    [Required(ErrorMessage = "Bitte geben Sie Ihre E-Mail-Adresse ein.")]
    [EmailAddress(ErrorMessage = "Bitte geben Sie eine gültige E-Mail-Adresse ein.")]
    public string Email { get; set; } = "";

    [BindProperty]
    [Required(ErrorMessage = "Bitte geben Sie Ihr Passwort ein.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    public async Task<IActionResult> OnPostAsync()
    {
        Email = (Email ?? "").Trim().ToLowerInvariant();

        if (!ModelState.IsValid)
            return Page();

        var user = await _db.Users.FirstOrDefaultAsync(
            u => u.Email.ToLower() == Email);

        if (user == null ||
            _passwordHasher.VerifyHashedPassword(
                user, user.PasswordHash, Password)
                == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(
                string.Empty,
                "E-Mail-Adresse oder Passwort ist falsch.");
            return Page();
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
            new(ClaimTypes.Email, user.Email)
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
        CookieAuthenticationDefaults.AuthenticationScheme,
        new ClaimsPrincipal(identity)
    );

        // Diagnostic messages
        Console.WriteLine("LOGIN SUCCESS: User signed in.");
        Console.WriteLine($"AUTHENTICATED: {HttpContext.User.Identity?.IsAuthenticated}");

            

        return Redirect("/Dashboard");
    }
}
