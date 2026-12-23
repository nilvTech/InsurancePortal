using System.Security.Claims;

namespace insureflow_portal.Services.Auth;

public sealed class AuthSession
{
    public string? AccessToken { get; private set; }
    public string? Username { get; private set; }
    public string? Email { get; private set; }
    public string? Role { get; private set; }

    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(AccessToken);

    public event Action? Changed;

    public void SignIn(string token, string? username, string? email, string? role)
    {
        AccessToken = token;
        Username = username;
        Email = email;
        Role = role;
        Changed?.Invoke();
    }

    public void SignOut()
    {
        AccessToken = null;
        Username = null;
        Email = null;
        Role = null;
        Changed?.Invoke();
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
}