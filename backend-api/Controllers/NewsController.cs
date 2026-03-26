using System.Security.Claims;
using BackendApi.DTOs.News;
using BackendApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BackendApi.Controllers;

[ApiController]
[Route("api/news")]
public class NewsController : ControllerBase
{
    private readonly INewsService _newsService;

    public NewsController(INewsService newsService)
    {
        _newsService = newsService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var news = await _newsService.GetAllAsync();
        return Ok(news);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var news = await _newsService.GetByIdAsync(id);

        if (news is null)
            return NotFound(new { message = "News not found." });

        return Ok(news);
    }

    [Authorize]
    [HttpGet("my")]
    public async Task<IActionResult> GetMyNews()
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        var news = await _newsService.GetMyNewsAsync(userId.Value);
        return Ok(news);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateNewsRequest request)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        var createdNews = await _newsService.CreateAsync(userId.Value, request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdNews.Id },
            createdNews);
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateNewsRequest request)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        var result = await _newsService.UpdateAsync(id, userId.Value, request);

        if (result.IsNotFound)
            return NotFound(new { message = "News not found." });

        if (result.IsForbidden)
            return Forbid();

        return Ok(result.News);
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        var result = await _newsService.DeleteAsync(id, userId.Value);

        if (result.IsNotFound)
            return NotFound(new { message = "News not found." });

        if (result.IsForbidden)
            return Forbid();

        return NoContent();
    }

    private int? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (int.TryParse(userIdClaim, out var userId))
            return userId;

        return null;
    }
}