using BackendApi.DTOs;

namespace BackendApi.Services.Interfaces;

public interface ITagService
{
    Task<KeyTagResponse> CreateKeyTagAsync(CreateKeyTagRequest request);
    Task<List<KeyTagResponse>> GetAllKeyTagsAsync();

    Task<ClusterTagResponse> CreateClusterTagAsync(CreateClusterTagRequest request);
    Task<List<ClusterTagResponse>> GetAllClusterTagsAsync();
    Task<List<ClusterTagResponse>> GetClusterTagsByKeyTagAsync(int keyTagId);

    Task<List<RawTagResponse>> SearchUserTagsAsync(string query, int limit);
}
