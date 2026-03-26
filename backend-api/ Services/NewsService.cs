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
            .Select(n => new NewsResponse
            {
                Id = n.Id,
                Title = n.Title,
                Summary = n.Summary,
                Category = n.Category,
                Tags = n.Tags,
                Content = n.Content,
                OwnerId = n.OwnerId,
                OwnerName = n.Owner.Name,
                CreatedAt = n.CreatedAt,
                UpdatedAt = n.UpdatedAt
            })
            .ToListAsync();
    }

    public async Task<NewsResponse?> GetByIdAsync(int id)
    {
        return await _context.News
            .Include(n => n.Owner)
            .Where(n => n.Id == id)
            .Select(n => new NewsResponse
            {
                Id = n.Id,
                Title = n.Title,
                Summary = n.Summary,
                Category = n.Category,
                Tags = n.Tags,
                Content = n.Content,
                OwnerId = n.OwnerId,
                OwnerName = n.Owner.Name,
                CreatedAt = n.CreatedAt,
                UpdatedAt = n.UpdatedAt
            })
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<NewsResponse>> GetMyNewsAsync(int ownerId)
    {
        return await _context.News
            .Include(n => n.Owner)
            .Where(n => n.OwnerId == ownerId)
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new NewsResponse
            {
                Id = n.Id,
                Title = n.Title,
                Summary = n.Summary,
                Category = n.Category,
                Tags = n.Tags,
                Content = n.Content,
                OwnerId = n.OwnerId,
                OwnerName = n.Owner.Name,
                CreatedAt = n.CreatedAt,
                UpdatedAt = n.UpdatedAt
            })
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

        return new NewsResponse
        {
            Id = createdNews.Id,
            Title = createdNews.Title,
            Summary = createdNews.Summary,
            Category = createdNews.Category,
            Tags = createdNews.Tags,
            Content = createdNews.Content,
            OwnerId = createdNews.OwnerId,
            OwnerName = createdNews.Owner.Name,
            CreatedAt = createdNews.CreatedAt,
            UpdatedAt = createdNews.UpdatedAt
        };
    }

    public async Task<UpdateNewsResult> UpdateAsync(int newsId, int ownerId, UpdateNewsRequest request)
    {
        var news = await _context.News
            .Include(n => n.Owner)
            .FirstOrDefaultAsync(n => n.Id == newsId);

        if (news is null)
        {
            return new UpdateNewsResult
            {
                IsNotFound = true
            };
        }

        if (news.OwnerId != ownerId)
        {
            return new UpdateNewsResult
            {
                IsForbidden = true
            };
        }

        news.Title = request.Title;
        news.Summary = request.Summary;
        news.Category = request.Category;
        news.Tags = request.Tags;
        news.Content = request.Content;
        news.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new UpdateNewsResult
        {
            IsSuccess = true,
            News = new NewsResponse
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
            }
        };
    }

    public async Task<DeleteNewsResult> DeleteAsync(int newsId, int ownerId)
    {
        var news = await _context.News
            .FirstOrDefaultAsync(n => n.Id == newsId);

        if (news is null)
        {
            return new DeleteNewsResult
            {
                IsNotFound = true
            };
        }

        if (news.OwnerId != ownerId)
        {
            return new DeleteNewsResult
            {
                IsForbidden = true
            };
        }

        _context.News.Remove(news);
        await _context.SaveChangesAsync();

        return new DeleteNewsResult
        {
            IsSuccess = true
        };
    }
}