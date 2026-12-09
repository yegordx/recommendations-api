using System.Security.Claims;
using BackendApi.DTOs;
using BackendApi.Models;
using BackendApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BackendApi.Controllers;

[ApiController]
[Route("api/posts")]
[Authorize]
public class PostsController : ControllerBase
{
    private readonly IPostService _posts;

    public PostsController(IPostService posts)
    {
        _posts = posts;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePostRequest request)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var ownerName = User.FindFirstValue(ClaimTypes.Name) ?? string.Empty;
        var response = await _posts.CreateAsync(userId, ownerName, request);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var post = await _posts.GetByIdAsync(id);
        return post is null ? NotFound() : Ok(post);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] int? ownerId = null)
    {
        var posts = await _posts.GetAllAsync(page, pageSize, ownerId);
        return Ok(posts);
    }

    [HttpGet("search")]
    [AllowAnonymous]
    public async Task<IActionResult> Search([FromQuery] string q, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        if (string.IsNullOrWhiteSpace(q)) return Ok(Array.Empty<object>());
        var posts = await _posts.SearchAsync(q.Trim(), page, pageSize);
        return Ok(posts);
    }

    [HttpPost("search/track")]
    public IActionResult TrackSearch([FromBody] TrackSearchRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Query)) return NoContent();
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        _ = _posts.TrackSearchAsync(userId, request.Query.Trim());
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return await _posts.DeleteAsync(id, userId) switch
        {
            DeleteResult.Ok => NoContent(),
            DeleteResult.Forbidden => Forbid(),
            _ => NotFound()
        };
    }
}
