using BackendApi.DTOs;
using BackendApi.Services;
using BackendApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BackendApi.Controllers;

[ApiController]
[Route("api/tags")]
public class TagsController : ControllerBase
{
    private readonly ITagService _tags;

    public TagsController(ITagService tags)
    {
        _tags = tags;
    }

    [HttpGet("keys")]
    public async Task<IActionResult> GetKeyTags()
    {
        return Ok(await _tags.GetAllKeyTagsAsync());
    }

    [HttpPost("keys")]
    [Authorize(Roles = TokenService.AdminRole)]
    public async Task<IActionResult> CreateKeyTag([FromBody] CreateKeyTagRequest request)
    {
        var result = await _tags.CreateKeyTagAsync(request);
        return CreatedAtAction(nameof(GetKeyTags), result);
    }

    [HttpGet("raw/search")]
    public async Task<IActionResult> SearchUserTags([FromQuery] string q, [FromQuery] int limit = 10)
    {
        if (string.IsNullOrWhiteSpace(q)) return Ok(Array.Empty<object>());
        var result = await _tags.SearchUserTagsAsync(q.Trim(), Math.Clamp(limit, 1, 20));
        return Ok(result);
    }

    [HttpGet("clusters")]
    public async Task<IActionResult> GetClusterTags([FromQuery] int? keyTagId = null)
    {
        var result = keyTagId.HasValue
            ? await _tags.GetClusterTagsByKeyTagAsync(keyTagId.Value)
            : await _tags.GetAllClusterTagsAsync();
        return Ok(result);
    }

    [HttpPost("clusters")]
    [Authorize(Roles = TokenService.AdminRole)]
    public async Task<IActionResult> CreateClusterTag([FromBody] CreateClusterTagRequest request)
    {
        try
        {
            var result = await _tags.CreateClusterTagAsync(request);
            return CreatedAtAction(nameof(GetClusterTags), result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
