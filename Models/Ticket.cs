using System.ComponentModel.DataAnnotations;

namespace TicketSystem.Models;

public class Ticket
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    
    [Required]
    [StringLength(30)]
    public string TicketType { get; set; } = "Incident";

    public AppUser? User { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = "";

    [Required]
    public string Description { get; set; } = "";

    [Required]
    [StringLength(30)]
    public string Status { get; set; } = "Open";

    [Required]
    [StringLength(20)]
    public string Priority { get; set; } = "Medium";

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = "";

    [Required]
    [StringLength(50)]
    public string EmployeeId { get; set; } = "";

    [Required]
    [StringLength(50)]
    public string Department { get; set; } = "";

    [Required]
    [EmailAddress]
    [StringLength(254)]
    public string Email { get; set; } = "";

    [Required]
    [StringLength(30)]
    public string Category { get; set; } = "";

    public DateTime? IncidentDate { get; set; }

    public string SelectedAssets { get; set; } = "";

    [StringLength(200)]
    public string? OtherAsset { get; set; }

    public string UploadedFiles { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}