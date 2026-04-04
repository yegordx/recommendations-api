namespace BackendApi.Models;

public class Interaction
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int PostId { get; set; }
    public Post Post { get; set; } = null!;

    public InteractionType InteractionType { get; set; }

    // Используется в основном для View
    public double? ViewDurationSeconds { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}