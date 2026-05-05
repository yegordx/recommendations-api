using BackendApi.Data;
using BackendApi.DTOs;
using BackendApi.Models;
using BackendApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly AppDbContext _db;

    public AnalyticsService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<AnalyticsResponse> GetUserAnalyticsAsync(int userId)
    {
        var interactions = await _db.Interactions
            .Where(i => i.UserId == userId)
            .Include(i => i.Post)
                .ThenInclude(p => p.PostClusterTags)
                    .ThenInclude(pct => pct.ClusterTag)
            .OrderBy(i => i.CreatedAt)
            .ToListAsync();

        var byType = interactions
            .GroupBy(i => i.InteractionType)
            .ToDictionary(g => g.Key.ToString(), g => g.Count());

        var topTopics = interactions
            .SelectMany(i => i.Post.PostClusterTags.Select(pct => pct.ClusterTag.Name))
            .GroupBy(name => name)
            .OrderByDescending(g => g.Count())
            .Take(6)
            .Select(g => new TopicCount { Name = g.Key, Count = g.Count() })
            .ToList();

        var since = DateTime.UtcNow.Date.AddDays(-6);
        var recent = interactions.Where(i => i.CreatedAt.Date >= since).ToList();

        var dailyActivity = Enumerable.Range(0, 7).Select(offset =>
        {
            var date = since.AddDays(offset);
            var day = recent.Where(i => i.CreatedAt.Date == date).ToList();
            return new DailyActivity
            {
                Date = date.ToString("MM-dd"),
                Views = day.Count(i => i.InteractionType == InteractionType.View),
                Likes = day.Count(i => i.InteractionType == InteractionType.Like),
                Dislikes = day.Count(i => i.InteractionType == InteractionType.Dislike),
                Saves = day.Count(i => i.InteractionType == InteractionType.Save),
            };
        }).ToList();

        return new AnalyticsResponse
        {
            InteractionsByType = byType,
            TopTopics = topTopics,
            DailyActivity = dailyActivity,
        };
    }
}
