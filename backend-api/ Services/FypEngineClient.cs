using BackendApi.DTOs;
using BackendApi.Services.Interfaces;

namespace BackendApi.Services;

public class FypEngineClient : IFypEngineClient
{
    private readonly ILogger<FypEngineClient> _logger;

    public FypEngineClient(ILogger<FypEngineClient> logger)
    {
        _logger = logger;
    }

    public Task UserInitAsync(FypUserInitRequest request)
    {
        _logger.LogInformation(
            "Stub FYP init interests for UserId={UserId}, KeyTagIds=[{KeyTagIds}]",
            request.UserId,
            string.Join(", ", request.KeyTagIds));

        return Task.CompletedTask;
    }

    public Task ProcessPostAsync(FypProcessPostRequest request)
    {
        _logger.LogInformation(
            "Stub FYP process post for PostId={PostId}",
            request.PostId);

        return Task.CompletedTask;
    }

    public Task UserUpdateAsync(FypUserUpdateRequest request)
    {
        _logger.LogInformation(
            "Stub FYP update profile for UserId={UserId}, InteractionId={InteractionId}",
            request.UserId,
            request.InteractionId);

        return Task.CompletedTask;
    }

    public Task<List<int>> GetRecommendationsAsync(int userId, int count)
    {
        _logger.LogInformation(
            "Stub FYP get recommendations for UserId={UserId}, Count={Count}",
            userId,
            count);

        return Task.FromResult(new List<int>());
    }
}