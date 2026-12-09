using BackendApi.Data;
using BackendApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.BackgroundJobs;

public class TrendingScoreJob : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(10);

    // interaction weights matching InteractionType enum values
    private static readonly Dictionary<InteractionType, double> Weights = new()
    {
        { InteractionType.View,    1.0 },
        { InteractionType.Click,   2.0 },
        { InteractionType.Like,    4.0 },
        { InteractionType.Dislike, -4.0 },
        { InteractionType.Save,    5.0 },
    };

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<TrendingScoreJob> _logger;

    public TrendingScoreJob(IServiceScopeFactory scopeFactory, ILogger<TrendingScoreJob> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // First run right at start, so new users get a trending feed without waiting 10 minutes.
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ComputeAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "TrendingScoreJob failed");
            }
            await Task.Delay(Interval, stoppingToken);
        }
    }

    private async Task ComputeAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var now = DateTime.UtcNow;

        var interactions = await db.Interactions
            .Select(i => new
            {
                i.PostId,
                i.InteractionType,
                i.CreatedAt
            })
            .ToListAsync(ct);

        var scores = interactions
            .GroupBy(i => i.PostId)
            .Select(g => new PostTrendingScore
            {
                PostId = g.Key,
                Score = g.Sum(i =>
                {
                    var ageHours = (now - i.CreatedAt).TotalHours;
                    return Weights.TryGetValue(i.InteractionType, out var w)
                        ? w * Math.Exp(-ageHours / 12.0)
                        : 0.0;
                }),
                ComputedAt = now
            })
            .ToList();

        var postIds = scores.Select(s => s.PostId).ToList();
        await db.PostTrendingScores
            .Where(pts => postIds.Contains(pts.PostId))
            .ExecuteDeleteAsync(ct);

        db.PostTrendingScores.AddRange(scores);
        await db.SaveChangesAsync(ct);

        _logger.LogInformation("TrendingScoreJob: updated {Count} post scores", scores.Count);
    }
}
