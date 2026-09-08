using System.Security.Claims;

namespace JwtAuthApi;

public interface IJwtTokenGenerator
{
    string GenerateToken(string username);
    ClaimsPrincipal ValidateToken(string token);
}