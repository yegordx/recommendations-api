using System.ComponentModel.DataAnnotations;

namespace BackendApi.Models;

public class User
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? SelectedInterests { get; set; }

    public string? UserEmbedding { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<News> NewsList { get; set; } = new List<News>();
    public ICollection<Interaction> Interactions { get; set; } = new List<Interaction>();
}