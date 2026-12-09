using BackendApi.Data;
using BackendApi.DTOs;
using BackendApi.Models;
using BackendApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Services;

public class InteractionService : IInteractionService
{
    private readonly AppDbContext _db;
    private readonly IFypEngineClient _fyp;

    public InteractionService(AppDbContext db, IFypEngineClient fyp)
    {
        _db = db;
        _fyp = fyp;
    }

    public async Task<InteractionResponse?> CreateAsync(int userId, CreateInteractionRequest request)
    {
        var postExists = await _db.Posts.AnyAsync(p => p.Id == request.PostId);
        if (!postExists) return null;

        var interaction = new Interaction
        {
            UserId = userId,
            PostId = request.PostId,
            InteractionType = request.InteractionType,
            ViewDurationSeconds = request.ViewDurationSeconds
        };

        _db.Interactions.Add(interaction);
        await _db.SaveChangesAsync();

        _ = _fyp.UserUpdateAsync(new FypUserUpdateRequest
        {
            UserId = userId,
            InteractionId = interaction.Id
        });

        return new InteractionResponse
        {
            Id = interaction.Id,
            UserId = interaction.UserId,
            PostId = interaction.PostId,
            InteractionType = interaction.InteractionType,
            ViewDurationSeconds = interaction.ViewDurationSeconds,
            CreatedAt = interaction.CreatedAt
        };
    }

    public async Task<List<InteractionResponse>> GetByUserIdAsync(int userId)
    {
        return await _db.Interactions
            .Where(i => i.UserId == userId)
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => new InteractionResponse
            {
                Id = i.Id,
                UserId = i.UserId,
                PostId = i.PostId,
                InteractionType = i.InteractionType,
                ViewDurationSeconds = i.ViewDurationSeconds,
                CreatedAt = i.CreatedAt
            })
            .ToListAsync();
    }
}
