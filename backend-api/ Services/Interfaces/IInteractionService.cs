using BackendApi.DTOs;

namespace BackendApi.Services.Interfaces;

public interface IInteractionService
{
    Task<InteractionResponse?> CreateAsync(int userId, CreateInteractionRequest request);
    Task<List<InteractionResponse>> GetByUserIdAsync(int userId);
}
