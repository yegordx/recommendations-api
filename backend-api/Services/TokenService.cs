using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BackendApi.Models;
using BackendApi.Services.Interfaces;
using BackendApi.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace BackendApi.Services;

public class TokenService : ITokenService
{
    public const string AdminRole = "admin";

    private readonly JwtSettings _jwtSettings;
    private readonly AdminSettings _admin;

    public TokenService(IOptions<JwtSettings> jwtOptions, IOptions<AdminSettings> adminOptions)
    {
        _jwtSettings = jwtOptions.Value;
        _admin = adminOptions.Value;
    }

    public string CreateToken(User user)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(ClaimTypes.Name, user.Name),
            new(ClaimTypes.NameIdentifier, user.Id.ToString())
        };

        if (_admin.Emails.Any(e => !string.IsNullOrWhiteSpace(e)
                                   && string.Equals(e.Trim(), user.Email, StringComparison.OrdinalIgnoreCase)))
            claims.Add(new Claim(ClaimTypes.Role, AdminRole));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiresInMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}