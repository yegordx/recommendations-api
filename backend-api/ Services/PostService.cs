using BackendApi.Data;
using BackendApi.DTOs;
using BackendApi.Models;
using BackendApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Services;

public class PostService : IPostService
{
    private readonly AppDbContext _db;
    private readonly IFypEngineClient _fyp;

    public PostService(AppDbContext db, IFypEngineClient fyp)
    {
        _db = db;
        _fyp = fyp;
    }

    public async Task<PostResponse> CreateAsync(int ownerId, string ownerName, CreatePostRequest request)
    {
        var post = new Post
        {
            Body = request.Body,
            OwnerId = ownerId
        };

        _db.Posts.Add(post);
        await _db.SaveChangesAsync();

        _ = _fyp.ProcessPostAsync(new FypProcessPostRequest { PostId = post.Id });

        return new PostResponse
        {
            Id = post.Id,
            Body = post.Body,
            OwnerId = post.OwnerId,
            OwnerName = ownerName,
            CreatedAt = post.CreatedAt,
            ClusterTags = []
        };
    }

    public async Task<PostResponse?> GetByIdAsync(int id)
    {
        var post = await _db.Posts
            .Include(p => p.Owner)
            .Include(p => p.PostClusterTags)
                .ThenInclude(pct => pct.ClusterTag)
                    .ThenInclude(ct => ct.KeyTag)
            .FirstOrDefaultAsync(p => p.Id == id);

        return post is null ? null : MapToResponse(post);
    }

    public async Task<List<PostResponse>> GetAllAsync(int page, int pageSize)
    {
        var posts = await _db.Posts
            .Include(p => p.Owner)
            .Include(p => p.PostClusterTags)
                .ThenInclude(pct => pct.ClusterTag)
                    .ThenInclude(ct => ct.KeyTag)
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return posts.Select(MapToResponse).ToList();
    }

    public async Task<List<PostResponse>> SearchAsync(string query, int page, int pageSize)
    {
        var pattern = $"%{query}%";
        var posts = await _db.Posts
            .Include(p => p.Owner)
            .Include(p => p.PostClusterTags)
                .ThenInclude(pct => pct.ClusterTag)
                    .ThenInclude(ct => ct.KeyTag)
            .Where(p => EF.Functions.ILike(p.Body, pattern))
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return posts.Select(MapToResponse).ToList();
    }

    public Task TrackSearchAsync(int userId, string query) =>
        _fyp.SearchUpdateAsync(new FypSearchUpdateRequest { UserId = userId, Query = query });

    public async Task<List<PostResponse>> GetByIdsAsync(List<int> ids)
    {
        var posts = await _db.Posts
            .Where(p => ids.Contains(p.Id))
            .Include(p => p.Owner)
            .Include(p => p.PostClusterTags)
                .ThenInclude(pct => pct.ClusterTag)
                    .ThenInclude(ct => ct.KeyTag)
            .ToListAsync();

        var postById = posts.ToDictionary(p => p.Id);
        return ids
            .Where(id => postById.ContainsKey(id))
            .Select(id => MapToResponse(postById[id]))
            .ToList();
    }

    public async Task<DeleteResult> DeleteAsync(int id, int requestingUserId)
    {
        var post = await _db.Posts.FindAsync(id);
        if (post is null) return DeleteResult.NotFound;
        if (post.OwnerId != requestingUserId) return DeleteResult.Forbidden;

        _db.Posts.Remove(post);
        await _db.SaveChangesAsync();
        return DeleteResult.Ok;
    }

    private static PostResponse MapToResponse(Post post) => new()
    {
        Id = post.Id,
        Body = post.Body,
        OwnerId = post.OwnerId,
        OwnerName = post.Owner?.Name ?? string.Empty,
        CreatedAt = post.CreatedAt,
        ClusterTags = post.PostClusterTags.Select(pct => new ClusterTagResponse
        {
            Id = pct.ClusterTag.Id,
            Name = pct.ClusterTag.Name,
            KeyTagId = pct.ClusterTag.KeyTagId,
            KeyTagName = pct.ClusterTag.KeyTag?.Name ?? string.Empty
        }).ToList()
    };
}
