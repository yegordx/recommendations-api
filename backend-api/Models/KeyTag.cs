using System.ComponentModel.DataAnnotations;
using BackendApi.Services.Interfaces;

namespace BackendApi.Models;

public class KeyTag : ITag
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public string? TagEmbedding { get; set; }

    public ICollection<ClusterTag> ClusterTags { get; set; } = new List<ClusterTag>();
}