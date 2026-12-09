namespace BackendApi.DTOs;

public class PostResponse
{
    public int Id { get; set; }
    public string Body { get; set; } = string.Empty;
    public int OwnerId { get; set; }
    public string OwnerName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int LikeCount { get; set; }
    public List<ClusterTagResponse> ClusterTags { get; set; } = new();
    public List<RawTagResponse> UserTags { get; set; } = new();
}
