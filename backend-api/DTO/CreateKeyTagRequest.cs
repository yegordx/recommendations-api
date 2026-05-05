using System.ComponentModel.DataAnnotations;

namespace BackendApi.DTOs;

public class CreateKeyTagRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}
