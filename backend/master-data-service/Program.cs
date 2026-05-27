using BuildingBlocks.Logging;
using BuildingBlocks.Observability;
using BuildingBlocks.Health;
using BuildingBlocks.Middleware;
using BuildingBlocks.Exceptions;
using BuildingBlocks.Security;
using BuildingBlocks.Data;
using MasterData.API.Data;
using MasterData.API.Features.Provinces;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
builder.Host.ConfigureSerilog("MasterData.API");

// Add services to the container.
builder.Services.AddCustomOpenTelemetry("MasterData.API");
builder.Services.AddCustomHealthChecks();

// Register Data Access
builder.Services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>(sp => 
    new DbConnectionFactory(builder.Configuration));
builder.Services.AddScoped<IProvinceRepository, ProvinceRepository>();

// Register CQRS
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

// Register Auth & Authorization
builder.Services.AddCustomJwtAuthentication(
    builder.Configuration["JwtSettings:Issuer"] ?? "https://identity.ilsystem.local",
    builder.Configuration["JwtSettings:Audience"] ?? "https://api.ilsystem.local",
    builder.Configuration["JwtSettings:SecretKey"] ?? "super-secret-key-that-is-at-least-32-chars-long"
);

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("action:masterdata:view", policy => policy.RequireClaim("permissions", "action:masterdata:view"))
    .AddPolicy("action:masterdata:manage", policy => policy.RequireClaim("permissions", "action:masterdata:manage"));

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
app.UseAuthentication();
app.UseAuthorization();

app.MapCustomHealthChecks();

// Map Feature Endpoints
app.MapProvinceEndpoints();

app.Run();
