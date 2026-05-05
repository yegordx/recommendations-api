using System.Security.Claims;
using BackendApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BackendApi.Controllers;

[ApiController]
[Route("api/recommendations")]
[Authorize]
public class RecommendationsController : ControllerBase
{
    private readonly IFypEngineClient _fyp;
    private readonly IPostService _posts;

    public RecommendationsController(IFypEngineClient fyp, IPostService posts)
    {
        _fyp = fyp;
        _posts = posts;
    }

    [HttpGet("fyp")]
    public async Task<IActionResult> GetFyp([FromQuery] int count = 20, [FromQuery] string? exclude = null)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var excludeIds = exclude?
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse) ?? [];
        var postIds = await _fyp.GetFypAsync(userId, count, excludeIds);
        var posts = await _posts.GetByIdsAsync(postIds);
        return Ok(posts);
    }
}
