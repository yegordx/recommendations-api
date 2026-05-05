using System.ComponentModel.DataAnnotations;
using BackendApi.Models;

namespace BackendApi.DTOs;

public class CreateInteractionRequest
{
    [Required]
    public int PostId { get; set; }

    [Required]
    public InteractionType InteractionType { get; set; }

    public double? ViewDurationSeconds { get; set; }
}
