using System.ComponentModel.DataAnnotations;
using BackendApi.Services.Interfaces;
using Pgvector;

namespace BackendApi.Models;

public class ClusterTag : ITag
{
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    public Vector? TagEmbedding { get; set; }

    public int KeyTagId { get; set; }
    public KeyTag KeyTag { get; set; } = null!;

    public ICollection<RawTag> RawTags { get; set; } = new List<RawTag>();
    public ICollection<PostClusterTag> PostClusterTags { get; set; } = new List<PostClusterTag>();
    public ICollection<UserInterestProfile> UserInterestProfiles { get; set; } = new List<UserInterestProfile>();
}