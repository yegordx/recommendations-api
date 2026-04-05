using BackendApi.DTOs;

namespace BackendApi.Services.Interfaces;

public interface IFypEngineClient
{
    Task UserInitialize(FypUserInitRequest request);
    Task ProcessPostAsync(FypProcessPostRequest request);
    Task UpdateUserProfileFromInteractionAsync(FypUpdateUserProfileRequest request);
    Task<List<int>> GetRecommendationsAsync(int userId, int count);
    
}