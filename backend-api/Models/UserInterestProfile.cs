namespace BackendApi.Models;

public class UserInterestProfile
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int ClusterTagId { get; set; }
    public ClusterTag ClusterTag { get; set; } = null!;

    public string? ShortTermEmbedding { get; set; }
    public string? LongTermEmbedding { get; set; }

    public double ShortTermWeight { get; set; }
    public double LongTermWeight { get; set; }

    public double ActualityScore { get; set; }

    public DateTime? LastInteractionAt { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}