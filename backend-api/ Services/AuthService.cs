using BackendApi.Data;
using BackendApi.DTOs;
using BackendApi.Models;
using BackendApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly ITokenService _tokenService;
    private readonly IFypEngineClient _fypEngineClient;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        AppDbContext context,
        ITokenService tokenService,
        IFypEngineClient fypEngineClient,
        ILogger<AuthService> logger)
    {
        _context = context;
        _tokenService = tokenService;
        _fypEngineClient = fypEngineClient;
        _logger = logger;
    }

    public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
    {
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email);

        if (existingUser is not null)
            return null;

        var user = new User
        {
            Name = request.Name,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        if (request.KeyTagIds is not null && request.KeyTagIds.Count > 0)
        {
            try
            {
                await _fypEngineClient.InitializeUserInterestsAsync(
                    new FypInitializeUserInterestsRequest
                    {
                        UserId = user.Id,
                        KeyTagIds = request.KeyTagIds
                    });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "FypEngine initialization failed for UserId={UserId}",
                    user.Id);
            }
        }

        var token = _tokenService.CreateToken(user);

        return new AuthResponse
        {
            Token = token,
            UserId = user.Id,
            Name = user.Name,
            Email = user.Email
        };
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email);

        if (user is null)
            return null;

        var isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

        if (!isPasswordValid)
            return null;

        var token = _tokenService.CreateToken(user);

        return new AuthResponse
        {
            Token = token,
            UserId = user.Id,
            Name = user.Name,
            Email = user.Email
        };
    }
}