
using System.Security.Claims;
using Microsoft.JSInterop;

namespace insureflow_portal.Services.Auth;

public sealed class AuthSession(IJSRuntime jsRuntime)
{
    private const string StorageKey = "insureflow.auth.session";

    public string? AccessToken { get; private set; }
    public string? Username { get; private set; }
    public string? Email { get; private set; }
    public string? Role { get; private set; }

    public bool IsAuthenticated =>
        !string.IsNullOrWhiteSpace(AccessToken);

    public event Action? Changed;

    public async Task SignInAsync(
        string token,
        string? username,
        string? email,
        string? role)
    {
        AccessToken = token;
        Username = username;
        Email = email;
        Role = role;

        await jsRuntime.InvokeVoidAsync(
            "sessionStorage.setItem",
            StorageKey,
            System.Text.Json.JsonSerializer.Serialize(
                new StoredSession(token, username, email, role)));

        Changed?.Invoke();
    }

    public async Task RestoreAsync()
    {
        try
        {
            var stored = await jsRuntime.InvokeAsync<string?>(
                "sessionStorage.getItem",
                StorageKey);

            if (string.IsNullOrWhiteSpace(stored))
                return;

            var session =
                System.Text.Json.JsonSerializer.Deserialize<StoredSession>(
                    stored);

            if (session is null ||
                string.IsNullOrWhiteSpace(session.AccessToken))
            {
                await ClearStorageAsync();
                return;
            }

            AccessToken = session.AccessToken;
            Username = session.Username;
            Email = session.Email;
            Role = session.Role;

            Changed?.Invoke();
        }
        catch (Microsoft.JSInterop.JSException)
        {
            // Browser storage is unavailable.
        }
    }

    public async Task SignOutAsync()
    {
        AccessToken = null;
        Username = null;
        Email = null;
        Role = null;

        await ClearStorageAsync();

        Changed?.Invoke();
    }

    private async Task ClearStorageAsync()
    {
        try
        {
            await jsRuntime.InvokeVoidAsync(
                "sessionStorage.removeItem",
                StorageKey);
        }
        catch (Microsoft.JSInterop.JSException)
        {
            // Browser storage is unavailable.
        }
    }

    public ClaimsPrincipal CreatePrincipal()
    {
        if (!IsAuthenticated)
            return new ClaimsPrincipal(new ClaimsIdentity());

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, Username ?? string.Empty),
            new(ClaimTypes.Email, Email ?? string.Empty)
        };

        if (!string.IsNullOrWhiteSpace(Role))
            claims.Add(new Claim(ClaimTypes.Role, Role));

        return new ClaimsPrincipal(
            new ClaimsIdentity(claims, "InsureFlow"));
    }

    private sealed record StoredSession(
        string AccessToken,
        string? Username,
        string? Email,
        string? Role);
}
