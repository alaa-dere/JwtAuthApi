using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace JwtAuthApi;

public class JwtTokenGenerator : IJwtTokenGenerator
{
    private readonly string _issuer;
    private readonly string _audience;
    private readonly SymmetricSecurityKey _securityKey;
    
    public JwtTokenGenerator(IOptions<JwtOptions> options)
    {
        var jwtOptions = options.Value;
        _issuer = jwtOptions.Issuer;
        _audience = jwtOptions.Audience;
        _securityKey = new SymmetricSecurityKey(Convert.FromBase64String(jwtOptions.Key));
    }
    
    public string GenerateToken(string username)
    {
        var signingCredentials = new SigningCredentials(_securityKey, SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, username)
        };
        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            expires: DateTime.UtcNow.AddMinutes(15),
            claims: claims,
            signingCredentials: signingCredentials);
        return new JwtSecurityTokenHandler().WriteToken(token);
        
    }

    public ClaimsPrincipal ValidateToken(string token)
    {
        var validationParameters = new TokenValidationParameters
        {
            ValidateAudience = true,
            ValidAudience =  _audience,
            
            ValidateIssuer =  true,
            ValidIssuer = _issuer,
            
            ValidateIssuerSigningKey =  true,
            IssuerSigningKey = _securityKey,
            
            ValidAlgorithms = new[]{SecurityAlgorithms.HmacSha256},
            
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
        var tokenHandler = new JwtSecurityTokenHandler();
        var principal = tokenHandler.ValidateToken(token, validationParameters, out _);
        return principal;
    }
}