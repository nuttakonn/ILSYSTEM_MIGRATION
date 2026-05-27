using BuildingBlocks.Logging;
using BuildingBlocks.Observability;
using BuildingBlocks.Health;
using BuildingBlocks.Middleware;
using BuildingBlocks.Exceptions;
using BuildingBlocks.Security;
using BuildingBlocks.Data;
using BuildingBlocks.Integrations;
using ILCore.Infrastructure.Data;
using ILCore.Infrastructure.Adapters;
using ILCore.Infrastructure.Repositories;
using ILCore.Infrastructure.Repositories.Loans;
using ILCore.Infrastructure.Repositories.Financial;
using ILCore.Infrastructure.Repositories.Servicing;
using ILCore.Infrastructure.Services.Validation;
using ILCore.Domain.Services.Validation;
using ILCore.Domain.Services.Validation.Rules;
using ILCore.Domain.Services.Servicing;
using ILCore.Application.Customers;
using ILCore.Application.Loans;
using ILCore.Application.Financial;
using ILCore.Application.Validation;
using ILCore.Application.Servicing;
using ILCore.API.Features.Customers;
using ILCore.API.Features.Loans;
using ILCore.API.Features.Validation;
using ILCore.API.Features.Financial;
using ILCore.API.Features.Servicing;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
builder.Host.ConfigureSerilog("ILCore.API");

// Add services to the container.
builder.Services.AddCustomOpenTelemetry("ILCore.API");
builder.Services.AddCustomHealthChecks();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICorrelationIdProvider, HttpContextCorrelationIdProvider>();

// Register Data Access & Transactions
builder.Services.AddSingleton<IDbConnectionFactory, CoreDbConnectionFactory>();
builder.Services.AddScoped<IDb2TransactionScope, Db2TransactionScope>();

// Register Repositories & Adapters
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ILoanRepository, LoanRepository>();
builder.Services.AddScoped<IFinancialJournalRepository, FinancialJournalRepository>();
builder.Services.AddScoped<IRepaymentRepository, RepaymentRepository>();
builder.Services.AddScoped<IAmloService, MockAmloAdapter>();
builder.Services.AddScoped<IHisunService, MockHisunAdapter>();

// Register Domain Services
builder.Services.AddScoped<IEligibilityRule<LoanEvaluationContext>, AgeEligibilityRule>();
builder.Services.AddScoped<IEligibilityRule<LoanEvaluationContext>, DsrEligibilityRule>();
builder.Services.AddScoped<IValidationEngine, LoanValidationEngine>();
builder.Services.AddScoped<IRepaymentEngine, RepaymentEngine>();

// Register CQRS
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

// Register Auth & Authorization
builder.Services.AddCustomJwtAuthentication(
    builder.Configuration["JwtSettings:Issuer"] ?? "https://identity.ilsystem.local",
    builder.Configuration["JwtSettings:Audience"] ?? "https://api.ilsystem.local",
    builder.Configuration["JwtSettings:SecretKey"] ?? "super-secret-key-that-is-at-least-32-chars-long"
);

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("action:customer:view", policy => policy.RequireClaim("permissions", "action:customer:view"))
    .AddPolicy("action:customer:manage", policy => policy.RequireClaim("permissions", "action:customer:manage"))
    .AddPolicy("action:loan:view", policy => policy.RequireClaim("permissions", "action:loan:view"))
    .AddPolicy("action:loan:originate", policy => policy.RequireClaim("permissions", "action:loan:originate"))
    .AddPolicy("action:loan:evaluate", policy => policy.RequireClaim("permissions", "action:loan:evaluate"))
    .AddPolicy("action:loan:disburse", policy => policy.RequireClaim("permissions", "action:loan:disburse"))
    .AddPolicy("action:loan:service", policy => policy.RequireClaim("permissions", "action:loan:service"));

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
app.MapCustomerEndpoints();
app.MapLoanEndpoints();
app.MapValidationEndpoints();
app.MapFinancialEndpoints();
app.MapServicingEndpoints();

app.Run();
