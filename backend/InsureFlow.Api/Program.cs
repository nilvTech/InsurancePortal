
using System.Text;
using InsureFlow.Api.Configuration;
using InsureFlow.Api.ExceptionHandling;
using InsureFlow.Api.Middleware;
using InsureFlow.Api.Security;
using InsureFlow.Api.Tenancy;
using InsureFlow.Application.DependencyInjection;
using InsureFlow.Application.Roles;
using InsureFlow.Application.Tenants;
using InsureFlow.Infrastructure.DependencyInjection;
using InsureFlow.Infrastructure.Persistence;
using InsureFlow.Infrastructure.Roles;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

using Serilog;

var builder = WebApplication.CreateBuilder(args);

// --------------------------------------------------
// SERILOG
// --------------------------------------------------

builder.Host.UseSerilog((context, services, configuration) =>
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .Enrich.WithProperty("Application", "InsureFlow.Api")
        .WriteTo.Console());

// --------------------------------------------------
// PROBLEM DETAILS
// --------------------------------------------------

builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        context.ProblemDetails.Extensions["traceId"] =
            context.HttpContext.TraceIdentifier;

        var correlationId =
            context.HttpContext.Items[
                CorrelationIdMiddleware.HeaderName]?.ToString();

        if (!string.IsNullOrWhiteSpace(correlationId))
        {
            context.ProblemDetails.Extensions["correlationId"] =
                correlationId;
        }
    };
});

builder.Services.AddExceptionHandler<InsureFlowExceptionHandler>();

// --------------------------------------------------
// MVC / CONTROLLERS
// --------------------------------------------------

builder.Services.AddControllers(options =>
{
    options.Filters.Add(
        new ProducesResponseTypeAttribute(
            StatusCodes.Status500InternalServerError));
});

builder.Services.AddHttpContextAccessor();

// --------------------------------------------------
// TENANT CONFIGURATION
// --------------------------------------------------

builder.Services.AddScoped<HttpTenantContext>();

builder.Services.AddScoped<ITenantContext>(sp =>
    sp.GetRequiredService<HttpTenantContext>());

builder.Services.AddScoped<ITenantContextAccessor>(sp =>
    sp.GetRequiredService<HttpTenantContext>());

// --------------------------------------------------
// SWAGGER
// --------------------------------------------------

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddInsureFlowApiVersioning();

// --------------------------------------------------
// APPLICATION / INFRASTRUCTURE
// --------------------------------------------------

builder.Services.AddInsureFlowApplication();

builder.Services.AddInsureFlowInfrastructure(
    builder.Configuration);

// --------------------------------------------------
// JWT AUTHENTICATION
// --------------------------------------------------

var jwtSecret = builder.Configuration["Jwt:Secret"];

if (string.IsNullOrWhiteSpace(jwtSecret))
{
    throw new InvalidOperationException(
        "JWT secret is missing. Configure Jwt:Secret using user secrets or an environment variable.");
}

if (Encoding.UTF8.GetByteCount(jwtSecret) < 32)
{
    throw new InvalidOperationException(
        "JWT secret must contain at least 32 bytes.");
}

var jwtIssuer = builder.Configuration["Jwt:Issuer"];

var jwtAudience = builder.Configuration["Jwt:Audience"];

if (string.IsNullOrWhiteSpace(jwtIssuer) ||
    string.IsNullOrWhiteSpace(jwtAudience))
{
    throw new InvalidOperationException(
        "JWT Issuer and Audience must be configured.");
}

builder.Services.AddSingleton<JwtTokenGenerator>();

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,

                ValidateAudience = true,
                ValidAudience = jwtAudience,

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSecret)),

                ClockSkew = TimeSpan.FromMinutes(1)
            };
    });

builder.Services.AddAuthorization();

// --------------------------------------------------
// HEALTH CHECKS
// --------------------------------------------------

builder.Services.AddHealthChecks()
    .AddCheck(
        "api",
        () => Microsoft.Extensions.Diagnostics.HealthChecks
            .HealthCheckResult.Healthy(),
        tags: ["ready"])
    .AddDbContextCheck<InsureFlowDbContext>(
        "database",
        tags: ["ready", "database"]);

// --------------------------------------------------
// BUILD APPLICATION
// --------------------------------------------------

var app = builder.Build();

// --------------------------------------------------
// MIDDLEWARE PIPELINE
// --------------------------------------------------

app.UseMiddleware<CorrelationIdMiddleware>();

app.UseExceptionHandler();

app.UseSerilogRequestLogging();

// Tenant resolution must run before authentication
// so tenant-aware login requests have tenant context.
app.UseMiddleware<TenantResolutionMiddleware>();

app.UseSwagger();

app.UseSwaggerUI();

app.UseHttpsRedirection();

// JWT authentication
app.UseAuthentication();

// Authorization
app.UseAuthorization();

// --------------------------------------------------
// ENDPOINTS
// --------------------------------------------------

app.MapControllers();

app.MapHealthChecks(
    "/health",
    new HealthCheckOptions());

app.MapHealthChecks(
    "/health/ready",
    new HealthCheckOptions
    {
        Predicate = check => check.Tags.Contains("ready")
    });

app.Run();

public partial class Program { }
