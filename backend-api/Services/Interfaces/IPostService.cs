using BackendApi.DTOs;
using BackendApi.Models;

namespace BackendApi.Services.Interfaces;

public interface IPostService
{
    Task<PostResponse> CreateAsync(int ownerId, string ownerName, CreatePostRequest request);
    Task<PostResponse?> GetByIdAsync(int id);
    Task<List<PostResponse>> GetAllAsync(int page, int pageSize, int? ownerId = null);
    Task<List<PostResponse>> SearchAsync(string query, int page, int pageSize);
    Task TrackSearchAsync(int userId, string query);
    Task<List<PostResponse>> GetByIdsAsync(List<int> ids);
    Task<DeleteResult> DeleteAsync(int id, int requestingUserId);
}
