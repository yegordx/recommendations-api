namespace BackendApi.Models;

public class PostTrendingScore
{
    public int PostId { get; set; }
    public Post Post { get; set; } = null!;

    public double Score { get; set; }
    public DateTime ComputedAt { get; set; } = DateTime.UtcNow;
}
