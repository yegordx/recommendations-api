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

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Post> Posts { get; set; } = new List<Post>();
    public ICollection<Interaction> Interactions { get; set; } = new List<Interaction>();
    public ICollection<UserInterestProfile> InterestProfiles { get; set; } = new List<UserInterestProfile>();
}