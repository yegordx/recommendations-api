using BackendApi.Models;

namespace BackendApi.Services.Interfaces;

public interface ITokenService
{
    string CreateToken(User user);
}