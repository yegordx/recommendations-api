using System.ComponentModel.DataAnnotations;

namespace BackendApi.Models;

public class Interaction
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int NewsId { get; set; }
    public News News { get; set; } = null!;

    [Required]
    public InteractionType InteractionType { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}