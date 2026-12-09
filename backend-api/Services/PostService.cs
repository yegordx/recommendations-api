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

        var userTags = new List<RawTagResponse>();

        if (request.Tags is { Count: > 0 })
        {
            var normalizedNames = request.Tags
                .Select(t => t.Trim().ToLowerInvariant())
                .Where(t => t.Length > 0)
                .Distinct()
                .ToList();

            foreach (var name in normalizedNames)
            {
                var rawTag = await _db.RawTags
                    .FirstOrDefaultAsync(r => r.Name == name && r.IsUserAdded);

                if (rawTag is null)
                {
                    rawTag = new RawTag { Name = name, IsUserAdded = true };
                    _db.RawTags.Add(rawTag);
                    await _db.SaveChangesAsync();
                }

                _db.PostRawTags.Add(new PostRawTag { PostId = post.Id, RawTagId = rawTag.Id });
                userTags.Add(new RawTagResponse { Id = rawTag.Id, Name = rawTag.Name });
            }

            await _db.SaveChangesAsync();
        }

        _ = _fyp.ProcessPostAsync(new FypProcessPostRequest { PostId = post.Id });

        return new PostResponse
        {
            Id = post.Id,
            Body = post.Body,
            OwnerId = post.OwnerId,
            OwnerName = ownerName,
            CreatedAt = post.CreatedAt,
            ClusterTags = [],
            UserTags = userTags
        };
    }

    public async Task<PostResponse?> GetByIdAsync(int id)
    {
        var post = await _db.Posts
            .Include(p => p.Owner)
            .Include(p => p.PostClusterTags)
                .ThenInclude(pct => pct.ClusterTag)
                    .ThenInclude(ct => ct.KeyTag)
            .Include(p => p.PostRawTags)
                .ThenInclude(prt => prt.RawTag)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post is null) return null;
        var response = MapToResponse(post);
        await AttachLikeCountsAsync([response]);
        return response;
    }

    public async Task<List<PostResponse>> GetAllAsync(int page, int pageSize, int? ownerId = null)
    {
        var query = _db.Posts.AsQueryable();
        if (ownerId is not null) query = query.Where(p => p.OwnerId == ownerId);

        var posts = await query
            .Include(p => p.Owner)
            .Include(p => p.PostClusterTags)
                .ThenInclude(pct => pct.ClusterTag)
                    .ThenInclude(ct => ct.KeyTag)
            .Include(p => p.PostRawTags)
                .ThenInclude(prt => prt.RawTag)
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return await WithLikeCountsAsync(posts.Select(MapToResponse).ToList());
    }

    public async Task<List<PostResponse>> SearchAsync(string query, int page, int pageSize)
    {
        // The query is searched literally: %, _ and \ typed by the user are not wildcards.
        var escaped = query.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
        var pattern = $"%{escaped}%";
        var posts = await _db.Posts
            .Include(p => p.Owner)
            .Include(p => p.PostClusterTags)
                .ThenInclude(pct => pct.ClusterTag)
                    .ThenInclude(ct => ct.KeyTag)
            .Include(p => p.PostRawTags)
                .ThenInclude(prt => prt.RawTag)
            .Where(p => EF.Functions.ILike(p.Body, pattern, "\\"))
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return await WithLikeCountsAsync(posts.Select(MapToResponse).ToList());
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
            .Include(p => p.PostRawTags)
                .ThenInclude(prt => prt.RawTag)
            .ToListAsync();

        var postById = posts.ToDictionary(p => p.Id);
        return await WithLikeCountsAsync(ids
            .Where(id => postById.ContainsKey(id))
            .Select(id => MapToResponse(postById[id]))
            .ToList());
    }

    private async Task<List<PostResponse>> WithLikeCountsAsync(List<PostResponse> responses)
    {
        await AttachLikeCountsAsync(responses);
        return responses;
    }

    /// <summary>Likes per post, counted once per user.</summary>
    private async Task AttachLikeCountsAsync(List<PostResponse> responses)
    {
        if (responses.Count == 0) return;
        var ids = responses.Select(r => r.Id).ToList();
        var counts = await _db.Interactions
            .Where(i => ids.Contains(i.PostId) && i.InteractionType == InteractionType.Like)
            .Select(i => new { i.PostId, i.UserId })
            .Distinct()
            .GroupBy(x => x.PostId)
            .Select(g => new { PostId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.PostId, x => x.Count);
        foreach (var r in responses)
            r.LikeCount = counts.GetValueOrDefault(r.Id);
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
        }).ToList(),
        UserTags = post.PostRawTags
            .Where(prt => prt.RawTag.IsUserAdded)
            .Select(prt => new RawTagResponse { Id = prt.RawTag.Id, Name = prt.RawTag.Name })
            .ToList()
    };
}
