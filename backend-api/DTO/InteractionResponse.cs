using BackendApi.Models;

namespace BackendApi.DTOs;

public class InteractionResponse
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int PostId { get; set; }
    public InteractionType InteractionType { get; set; }
    public double? ViewDurationSeconds { get; set; }
    public DateTime CreatedAt { get; set; }
}
