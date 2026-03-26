using BackendApi.Data;
using BackendApi.DTOs.News;
using BackendApi.Models;
using BackendApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Services;

public class NewsService : INewsService
{
    private readonly AppDbContext _context;

    public NewsService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<NewsResponse>> GetAllAsync()
    {
        return await _context.News
            .Include(n => n.Owner)
            .OrderByDescending(n => n.CreatedAt)
            .Select(MapToResponse())
            .ToListAsync();
    }

    public async Task<NewsResponse?> GetByIdAsync(int id)
    {
        return await _context.News
            .Include(n => n.Owner)
            .Where(n => n.Id == id)
            .Select(MapToResponse())
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<NewsResponse>> GetMyNewsAsync(int ownerId)
    {
        return await _context.News
            .Include(n => n.Owner)
            .Where(n => n.OwnerId == ownerId)
            .OrderByDescending(n => n.CreatedAt)
            .Select(MapToResponse())
            .ToListAsync();
    }

    public async Task<NewsResponse> CreateAsync(int ownerId, CreateNewsRequest request)
    {
        var news = new News
        {
            Title = request.Title,
            Summary = request.Summary,
            Category = request.Category,
            Tags = request.Tags,
            Content = request.Content,
            OwnerId = ownerId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.News.Add(news);
        await _context.SaveChangesAsync();

        var createdNews = await _context.News
            .Include(n => n.Owner)
            .FirstAsync(n => n.Id == news.Id);

        return MapToResponseObject(createdNews);
    }

    public async Task<NewsResponse?> UpdateAsync(int newsId, int ownerId, UpdateNewsRequest request)
    {
        var news = await _context.News
            .Include(n => n.Owner)
            .FirstOrDefaultAsync(n => n.Id == newsId);

        if (news is null)
            return null;

        if (news.OwnerId != ownerId)
            return null;

        news.Title = request.Title;
        news.Summary = request.Summary;
        news.Category = request.Category;
        news.Tags = request.Tags;
        news.Content = request.Content;
        news.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToResponseObject(news);
    }

    public async Task<bool> DeleteAsync(int newsId, int ownerId)
    {
        var news = await _context.News
            .FirstOrDefaultAsync(n => n.Id == newsId);

        if (news is null)
            return false;

        if (news.OwnerId != ownerId)
            return false;

        _context.News.Remove(news);
        await _context.SaveChangesAsync();

        return true;
    }

    private static System.Linq.Expressions.Expression<Func<News, NewsResponse>> MapToResponse()
    {
        return news => new NewsResponse
        {
            Id = news.Id,
            Title = news.Title,
            Summary = news.Summary,
            Category = news.Category,
            Tags = news.Tags,
            Content = news.Content,
            OwnerId = news.OwnerId,
            OwnerName = news.Owner.Name,
            CreatedAt = news.CreatedAt,
            UpdatedAt = news.UpdatedAt
        };
    }

    private static NewsResponse MapToResponseObject(News news)
    {
        return new NewsResponse
        {
            Id = news.Id,
            Title = news.Title,
            Summary = news.Summary,
            Category = news.Category,
            Tags = news.Tags,
            Content = news.Content,
            OwnerId = news.OwnerId,
            OwnerName = news.Owner.Name,
            CreatedAt = news.CreatedAt,
            UpdatedAt = news.UpdatedAt
        };
    }
}