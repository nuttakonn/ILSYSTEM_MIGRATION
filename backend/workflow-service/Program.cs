using BuildingBlocks.Logging;
using BuildingBlocks.Observability;
using BuildingBlocks.Health;
using BuildingBlocks.Middleware;
using BuildingBlocks.Exceptions;
using BuildingBlocks.Security;
using Workflow.API.Features.Approvals;
using Workflow.API.Interfaces;
using Workflow.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
builder.Host.ConfigureSerilog("Workflow.API");

// Add services to the container.
builder.Services.AddCustomOpenTelemetry("Workflow.API");
builder.Services.AddCustomHealthChecks();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICorrelationIdProvider, HttpContextCorrelationIdProvider>();

// Register Engine
builder.Services.AddScoped<IApprovalEngine, MockApprovalEngine>();

// Register CQRS
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

// Register Auth
builder.Services.AddCustomJwtAuthentication(
    builder.Configuration["JwtSettings:Issuer"] ?? "https://identity.ilsystem.local",
    builder.Configuration["JwtSettings:Audience"] ?? "https://api.ilsystem.local",
    builder.Configuration["JwtSettings:SecretKey"] ?? "super-secret-key-that-is-at-least-32-chars-long"
);
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("action:loan:approve", policy => policy.RequireClaim("permissions", "action:loan:approve"));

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

app.MapApprovalEndpoints();

app.Run();
