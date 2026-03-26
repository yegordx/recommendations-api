using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BackendApi.Controllers;

[ApiController]
[Route("api/[news]")]
public class NewsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        // TODO: Получить все новости
        return Ok(new { message = "Get all news" });
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        // TODO: Получить новость по id
        return Ok(new { message = $"Get news by id = {id}" });
    }

    [Authorize]
    [HttpGet("my")]
    public IActionResult GetMyNews()
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        // TODO: Получить только новости текущего пользователя
        return Ok(new { message = $"Get my news for userId = {userId}" });
    }

    [Authorize]
    [HttpPost]
    public IActionResult Create()
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        // TODO: Создать новость от имени текущего пользователя
        return Ok(new { message = $"Create news for userId = {userId}" });
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public IActionResult Update(int id)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        // TODO:
        // 1. Найти новость
        // 2. Проверить, что она принадлежит текущему пользователю
        // 3. Обновить её
        return Ok(new { message = $"Update news id = {id} by userId = {userId}" });
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        // TODO:
        // 1. Найти новость
        // 2. Проверить, что она принадлежит текущему пользователю
        // 3. Удалить её
        return Ok(new { message = $"Delete news id = {id} by userId = {userId}" });
    }

    private int? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (int.TryParse(userIdClaim, out var userId))
            return userId;

        return null;
    }
}