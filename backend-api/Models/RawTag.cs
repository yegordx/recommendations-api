using System.ComponentModel.DataAnnotations;
using BackendApi.Services.Interfaces;
using Pgvector;

namespace BackendApi.Models;

public class RawTag : ITag
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public Vector? TagEmbedding { get; set; }

    public int? ClusterTagId { get; set; }
    public ClusterTag? ClusterTag { get; set; }

    public bool IsUserAdded { get; set; }

    public ICollection<PostRawTag> PostRawTags { get; set; } = new List<PostRawTag>();
}