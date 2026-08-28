// See https://aka.ms/new-console-template for more information

using Microsoft.AspNetCore.Builder;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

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

app.Run();