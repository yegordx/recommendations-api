using BackendApi.DTOs;

namespace BackendApi.Services.Interfaces;

public interface IAnalyticsService
{
    Task<AnalyticsResponse> GetUserAnalyticsAsync(int userId);
}
