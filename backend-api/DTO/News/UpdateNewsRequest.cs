using System.ComponentModel.DataAnnotations;

namespace BackendApi.DTOs.News;

public class UpdateNewsRequest
{
    [Required]
    [MaxLength(300)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Summary { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Category { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Tags { get; set; }

    [Required]
    public string Content { get; set; } = string.Empty;
}