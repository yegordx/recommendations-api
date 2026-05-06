using System.ComponentModel.DataAnnotations;

namespace BackendApi.DTOs;

public class CreatePostRequest
{
    [Required]
    [MinLength(1)]
    public string Body { get; set; } = string.Empty;

    public List<string>? Tags { get; set; }
}
