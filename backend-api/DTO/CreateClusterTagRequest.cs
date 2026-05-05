using System.ComponentModel.DataAnnotations;

namespace BackendApi.DTOs;

public class CreateClusterTagRequest
{
    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public int KeyTagId { get; set; }
}
