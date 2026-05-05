using System.Security.Claims;
using BackendApi.DTOs;
using BackendApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BackendApi.Controllers;

[ApiController]
[Route("api/interactions")]
[Authorize]
public class InteractionsController : ControllerBase
{
    private readonly IInteractionService _interactions;

    public InteractionsController(IInteractionService interactions)
    {
        _interactions = interactions;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateInteractionRequest request)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var response = await _interactions.CreateAsync(userId, request);
        return response is null ? NotFound("Post not found.") : Ok(response);
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMine()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _interactions.GetByUserIdAsync(userId);
        return Ok(result);
    }
}
