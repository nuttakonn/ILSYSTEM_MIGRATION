using BuildingBlocks.Logging;
using BuildingBlocks.Observability;
using BuildingBlocks.Health;
using BuildingBlocks.Middleware;
using BuildingBlocks.Exceptions;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
builder.Host.ConfigureSerilog("Gateway.API");

// Add services to the container.
builder.Services.AddCustomOpenTelemetry("Gateway.API");
builder.Services.AddCustomHealthChecks();

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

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
app.MapReverseProxy();

app.Run();
