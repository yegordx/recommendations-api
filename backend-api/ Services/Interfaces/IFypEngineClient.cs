using BackendApi.DTOs;

namespace BackendApi.Services.Interfaces;

public interface IFypEngineClient
{
    Task UserInitAsync(FypUserInitRequest request); //attach interests to user on mentioned KeyTagIds
    Task ProcessPostAsync(FypProcessPostRequest request); //attach ClusterTag, embeddings of post and RawTags to post
    Task UserUpdateAsync(FypUserUpdateRequest request); //update Users Interest Profile based on interaction
    Task SearchUpdateAsync(FypSearchUpdateRequest request); //update Users Interest Profile based on search query
    Task<List<int>> GetFypAsync(int userId, int count, IEnumerable<int>? excludeIds = null);
}