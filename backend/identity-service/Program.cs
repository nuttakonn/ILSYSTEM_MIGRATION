using BuildingBlocks.Logging;
using BuildingBlocks.Observability;
using BuildingBlocks.Health;
using BuildingBlocks.Middleware;
using BuildingBlocks.Exceptions;
using Identity.API.Models;
using Identity.API.Services;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
builder.Host.ConfigureSerilog("Identity.API");

// Add services to the container.
builder.Services.AddCustomOpenTelemetry("Identity.API");
builder.Services.AddCustomHealthChecks();

// Add Token Service
builder.Services.AddScoped<ITokenService, TokenService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<GlobalExceptionHandler>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapCustomHealthChecks();

// Auth Endpoints
var authGroup = app.MapGroup("/api/auth");

authGroup.MapPost("/login", (LoginRequest request, ITokenService tokenService, HttpContext context) =>
{
    // Mock user validation
    if (request.Username == "admin" && request.Password == "password123")
    {
        var accessToken = tokenService.GenerateAccessToken("1", "admin", "B001", ["Admin", "User"]);
        var refreshToken = tokenService.GenerateRefreshToken();

        context.Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddDays(7)
        });

        return Results.Ok(new TokenResponse(accessToken, refreshToken));
    }

    return Results.Unauthorized();
});

authGroup.MapPost("/refresh", (HttpContext context, ITokenService tokenService) =>
{
    var refreshToken = context.Request.Cookies["refreshToken"];

    if (string.IsNullOrEmpty(refreshToken))
    {
        return Results.Unauthorized();
    }

    // In a real app, validate the refresh token against a database/cache
    var accessToken = tokenService.GenerateAccessToken("1", "admin", "B001", ["Admin", "User"]);
    var newRefreshToken = tokenService.GenerateRefreshToken();

    context.Response.Cookies.Append("refreshToken", newRefreshToken, new CookieOptions
    {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.Strict,
        Expires = DateTimeOffset.UtcNow.AddDays(7)
    });

    return Results.Ok(new TokenResponse(accessToken, newRefreshToken));
});

authGroup.MapPost("/logout", (HttpContext context) =>
{
    context.Response.Cookies.Delete("refreshToken");
    return Results.Ok();
});

app.Run();
