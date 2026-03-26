using BackendApi.DTOs.News;

namespace BackendApi.Services.Interfaces;

public interface INewsService
{
    Task<IEnumerable<NewsResponse>> GetAllAsync();
    Task<NewsResponse?> GetByIdAsync(int id);
    Task<IEnumerable<NewsResponse>> GetMyNewsAsync(int ownerId);
    Task<NewsResponse> CreateAsync(int ownerId, CreateNewsRequest request);

    Task<UpdateNewsResult> UpdateAsync(int newsId, int ownerId, UpdateNewsRequest request);
    Task<DeleteNewsResult> DeleteAsync(int newsId, int ownerId);
}