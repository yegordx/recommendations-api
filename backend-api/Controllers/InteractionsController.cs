using System.Security.Claims;
using BackendApi.Data;
using BackendApi.DTOs;
using BackendApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InteractionsController : ControllerBase
{
    private readonly AppDbContext _context;

    public InteractionsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> CreateInteraction([FromBody] CreateInteractionDto dto)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrWhiteSpace(userIdClaim))
            return Unauthorized("User id was not found in token.");

        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized("Invalid user id in token.");

        var news = await _context.News.FindAsync(dto.NewsId);
        if (news is null)
            return NotFound(new { message = "News not found." });

        var interaction = new Interaction
        {
            UserId = userId,
            NewsId = dto.NewsId,
            InteractionType = dto.InteractionType,
            CreatedAt = DateTime.UtcNow
        };

        _context.Interactions.Add(interaction);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetInteractionById),
            new { id = interaction.Id },
            interaction);
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyInteractions()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrWhiteSpace(userIdClaim))
            return Unauthorized("User id was not found in token.");

        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized("Invalid user id in token.");

        var interactions = await _context.Interactions
            .Where(i => i.UserId == userId)
            .Include(i => i.News)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();

        return Ok(interactions);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetInteractionById(int id)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrWhiteSpace(userIdClaim))
            return Unauthorized("User id was not found in token.");

        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized("Invalid user id in token.");

        var interaction = await _context.Interactions
            .Include(i => i.News)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (interaction is null)
            return NotFound(new { message = "Interaction not found." });

        if (interaction.UserId != userId)
            return Forbid();

        return Ok(interaction);
    }
}