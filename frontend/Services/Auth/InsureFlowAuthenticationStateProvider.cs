using Microsoft.AspNetCore.Components.Authorization;

namespace insureflow_portal.Services.Auth;

public sealed class InsureFlowAuthenticationStateProvider
    : AuthenticationStateProvider, IDisposable
{
    private readonly AuthSession _session;

    public InsureFlowAuthenticationStateProvider(AuthSession session)
    {
        _session = session;
        _session.Changed += OnSessionChanged;
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var state = new AuthenticationState(_session.CreatePrincipal());
        return Task.FromResult(state);
    }

    private void OnSessionChanged()
    {
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public void Dispose()
    {
        _session.Changed -= OnSessionChanged;
    }
}