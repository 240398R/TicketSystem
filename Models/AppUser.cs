
using System.ComponentModel.DataAnnotations;

namespace TicketSystem.Models;

public class AppUser
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FirstName { get; set; } = "";

    [Required, MaxLength(100)]
    public string LastName { get; set; } = "";

    [Required, MaxLength(256)]
    public string Email { get; set; } = "";

    [MaxLength(100)]
    public string? Username { get; set; }

    [MaxLength(100)]
    public string? Department { get; set; }

    [MaxLength(30)]
    public string? Telephone { get; set; }

    [MaxLength(30)]
    public string? MobileTelephone { get; set; }

    [Required]
    public string PasswordHash { get; set; } = "";
}
