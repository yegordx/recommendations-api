namespace BackendApi.Models;

public class PostClusterTag
{
    public int PostId { get; set; }
    public Post Post { get; set; } = null!;

    public int ClusterTagId { get; set; }
    public ClusterTag ClusterTag { get; set; } = null!;
}