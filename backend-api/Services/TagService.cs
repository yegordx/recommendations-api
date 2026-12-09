using BackendApi.Data;
using BackendApi.DTOs;
using BackendApi.Models;
using BackendApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Services;

public class TagService : ITagService
{
    private readonly AppDbContext _db;

    public TagService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<KeyTagResponse> CreateKeyTagAsync(CreateKeyTagRequest request)
    {
        var tag = new KeyTag { Name = request.Name };
        _db.KeyTags.Add(tag);
        await _db.SaveChangesAsync();
        return new KeyTagResponse { Id = tag.Id, Name = tag.Name };
    }

    public async Task<List<KeyTagResponse>> GetAllKeyTagsAsync()
    {
        return await _db.KeyTags
            .Select(k => new KeyTagResponse { Id = k.Id, Name = k.Name })
            .ToListAsync();
    }

    public async Task<ClusterTagResponse> CreateClusterTagAsync(CreateClusterTagRequest request)
    {
        var keyTag = await _db.KeyTags.FindAsync(request.KeyTagId)
            ?? throw new KeyNotFoundException($"KeyTag {request.KeyTagId} not found.");

        var tag = new ClusterTag { Name = request.Name, KeyTagId = request.KeyTagId };
        _db.ClusterTags.Add(tag);
        await _db.SaveChangesAsync();

        return new ClusterTagResponse
        {
            Id = tag.Id,
            Name = tag.Name,
            KeyTagId = tag.KeyTagId,
            KeyTagName = keyTag.Name
        };
    }

    public async Task<List<ClusterTagResponse>> GetAllClusterTagsAsync()
    {
        return await _db.ClusterTags
            .Include(c => c.KeyTag)
            .Select(c => new ClusterTagResponse
            {
                Id = c.Id,
                Name = c.Name,
                KeyTagId = c.KeyTagId,
                KeyTagName = c.KeyTag.Name
            })
            .ToListAsync();
    }

    public async Task<List<ClusterTagResponse>> GetClusterTagsByKeyTagAsync(int keyTagId)
    {
        return await _db.ClusterTags
            .Where(c => c.KeyTagId == keyTagId)
            .Include(c => c.KeyTag)
            .Select(c => new ClusterTagResponse
            {
                Id = c.Id,
                Name = c.Name,
                KeyTagId = c.KeyTagId,
                KeyTagName = c.KeyTag.Name
            })
            .ToListAsync();
    }

    public async Task<List<RawTagResponse>> SearchUserTagsAsync(string query, int limit)
    {
        var pattern = $"%{query.ToLowerInvariant()}%";
        return await _db.RawTags
            .Where(r => r.IsUserAdded && EF.Functions.ILike(r.Name, pattern))
            .OrderBy(r => r.Name)
            .Take(limit)
            .Select(r => new RawTagResponse { Id = r.Id, Name = r.Name })
            .ToListAsync();
    }
}
