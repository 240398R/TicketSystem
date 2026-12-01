
using System.ComponentModel.DataAnnotations;

namespace TicketSystem.Models;

public class TicketActivity
{
    public int Id { get; set; }

    [Required]
    public int TicketId { get; set; }

    public Ticket? Ticket { get; set; }

    [Required]
    [StringLength(200)]
    public string ActivityType { get; set; } = "";

    [Required]
    [StringLength(500)]
    public string Description { get; set; } = "";

    [Required]
    [StringLength(100)]
    public string PerformedBy { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
