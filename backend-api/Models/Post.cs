using System.ComponentModel.DataAnnotations;
using Pgvector;

namespace BackendApi.Models;

public class Post
{
    public int Id { get; set; }

    [Required]
    public string Body { get; set; } = string.Empty;

    public Vector? PostEmbedding { get; set; }

    public int OwnerId { get; set; }
    public User Owner { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<PostRawTag> PostRawTags { get; set; } = new List<PostRawTag>();
    public ICollection<PostClusterTag> PostClusterTags { get; set; } = new List<PostClusterTag>();
    public ICollection<Interaction> Interactions { get; set; } = new List<Interaction>();
}