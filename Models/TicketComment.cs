
using System.ComponentModel.DataAnnotations;

namespace TicketSystem.Models;

public class TicketComment
{
    public int Id { get; set; }

    [Required]
    public int TicketId { get; set; }

    public Ticket? Ticket { get; set; }

    [Required]
    [StringLength(2000)]
    public string Message { get; set; } = "";

    [Required]
    [StringLength(100)]
    public string AuthorName { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
