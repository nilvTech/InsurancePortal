
using insureflow_portal.Components;
using insureflow_portal.Configuration;
using insureflow_portal.Services.Api;
using insureflow_portal.Services.Dashboard;
using insureflow_portal.Services.Patients;
using insureflow_portal.Services.Insurance;
using insureflow_portal.Services.Eligibility;
using insureflow_portal.Services.Authorizations;
using insureflow_portal.Services.Providers;
using insureflow_portal.Services.Claims;
using insureflow_portal.Services.Denials;
using insureflow_portal.Services.Appeals;
using insureflow_portal.Services.Auth;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebApplication.CreateBuilder(args);

// API configuration
builder.Services
    .AddOptions<ApiSettings>()
    .Bind(builder.Configuration.GetSection(ApiSettings.SectionName))
    .Validate(
        settings => Uri.TryCreate(
            settings.BaseUrl,
            UriKind.Absolute,
            out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttp ||
             uri.Scheme == Uri.UriSchemeHttps),
        "ApiSettings:BaseUrl must be a valid HTTP or HTTPS URL.")
    .Validate(
        settings => settings.TenantId is null ||
                    settings.TenantId > 0,
        "ApiSettings:TenantId must be a positive number.")
    .ValidateOnStart();

// Shared API client
builder.Services.AddHttpClient<IApiClient, ApiClient>(
    (serviceProvider, httpClient) =>
    {
        var settings = serviceProvider
            .GetRequiredService<
                Microsoft.Extensions.Options.IOptions<ApiSettings>>()
            .Value;

        httpClient.BaseAddress = new Uri(
            settings.BaseUrl.TrimEnd('/') + "/");

        if (settings.TenantId.HasValue)
        {
            httpClient.DefaultRequestHeaders.Remove("X-Tenant-ID");

            httpClient.DefaultRequestHeaders.Add(
                "X-Tenant-ID",
                settings.TenantId.Value.ToString());
        }
    });

builder.Services.AddScoped<IDashboardApiService, DashboardApiService>();
builder.Services.AddScoped<IPatientApiService, PatientApiService>();
builder.Services.AddScoped<IPayerApiService, PayerApiService>();
builder.Services.AddScoped<IInsurancePlanApiService, InsurancePlanApiService>();
builder.Services.AddScoped<IPatientInsuranceApiService, PatientInsuranceApiService>();
builder.Services.AddScoped<IEligibilityApiService, EligibilityApiService>();
builder.Services.AddScoped<IAuthorizationApiService, AuthorizationApiService>();
builder.Services.AddScoped<IProviderApiService, ProviderApiService>();
builder.Services.AddScoped<IClaimApiService, ClaimApiService>();
builder.Services.AddScoped<IDenialApiService, DenialApiService>();
builder.Services.AddScoped<IAppealApiService, AppealApiService>();
builder.Services.AddScoped<AuthSession>();

// Authentication and authorization
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/";
        options.AccessDeniedPath = "/";
    });

builder.Services.AddAuthorization();
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddScoped<AuthSession>();
builder.Services.AddScoped<
    AuthenticationStateProvider,
    InsureFlowAuthenticationStateProvider>();

// Blazor services
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute(
    "/not-found",
    createScopeForStatusCodePages: true);

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
