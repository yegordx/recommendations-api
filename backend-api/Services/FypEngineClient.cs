using System.Net.Http.Json;
using BackendApi.DTOs;
using BackendApi.Services.Interfaces;
using BackendApi.Settings;
using Microsoft.Extensions.Options;

namespace BackendApi.Services;

public class FypEngineClient : IFypEngineClient
{
    private readonly HttpClient _http;
    private readonly ILogger<FypEngineClient> _logger;

    public FypEngineClient(HttpClient http, IOptions<FypEngineSettings> options, ILogger<FypEngineClient> logger)
    {
        _http = http;
        _http.BaseAddress = new Uri(options.Value.BaseUrl);
        _logger = logger;
    }

    public async Task UserInitAsync(FypUserInitRequest request)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("/fyp/user/init", request);
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "FypEngine UserInit failed for UserId={UserId}", request.UserId);
        }
    }

    public async Task ProcessPostAsync(FypProcessPostRequest request)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("/fyp/post/process", request);
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "FypEngine ProcessPost failed for PostId={PostId}", request.PostId);
        }
    }

    public async Task UserUpdateAsync(FypUserUpdateRequest request)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("/fyp/user/update", request);
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "FypEngine UserUpdate failed for UserId={UserId}", request.UserId);
        }
    }

    public async Task SearchUpdateAsync(FypSearchUpdateRequest request)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("/fyp/search/update", request);
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "FypEngine SearchUpdate failed for UserId={UserId}", request.UserId);
        }
    }

    public async Task<List<int>> GetFypAsync(int userId, int count, IEnumerable<int>? excludeIds = null)
    {
        try
        {
            var url = $"/fyp?user_id={userId}&count={count}";
            if (excludeIds is not null)
            {
                var ids = string.Join(",", excludeIds);
                if (ids.Length > 0)
                    url += $"&exclude={ids}";
            }
            var result = await _http.GetFromJsonAsync<List<int>>(url);
            return result ?? [];
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "FypEngine GetFyp failed for UserId={UserId}", userId);
            return [];
        }
    }
}
