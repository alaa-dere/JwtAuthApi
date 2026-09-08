using JwtAuthApi;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
var secretKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key is missing");
var issuer = builder.Configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("Jwt:Issuer is missing");
var audience = builder.Configuration["Jwt:Audience"] ?? throw new InvalidOperationException("Jwt:Audience is missing");
var securityKey = new SymmetricSecurityKey(Convert.FromBase64String(secretKey));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = true,
            ValidAudience = audience,

            ValidateIssuer = true,
            ValidIssuer = issuer,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = securityKey,

            ValidAlgorithms = new[]
            {
                SecurityAlgorithms.HmacSha256
            },

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => "Welcome to JwtAuthApi!");
app.MapGet("/weather", () =>
{
    return new
    {
        Message = "You are authorised",
        Temperature = 25,
        City = "Berlin"
    };
}).RequireAuthorization();
app.MapPost("/login", (JwtTokenGenerator tokenGenerator) =>
{
    var token = tokenGenerator.GenerateToken("alaa");
    return Results.Ok(new
    {
        Token = token
    });
});

app.Run();