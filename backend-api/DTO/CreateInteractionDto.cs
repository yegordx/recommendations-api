using BackendApi.Models;
using System.ComponentModel.DataAnnotations;

namespace BackendApi.DTOs;

public class CreateInteractionDto
{
    [Required]
    public int NewsId { get; set; }

    [Required]
    public InteractionType InteractionType { get; set; }
}