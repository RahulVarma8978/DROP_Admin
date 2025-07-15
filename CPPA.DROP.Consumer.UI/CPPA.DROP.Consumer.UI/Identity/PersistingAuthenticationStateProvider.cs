using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace CPPA.DROP.Consumer.UI.Identity;

/// <summary>
/// Persists the current AuthenticationState into PersistentComponentState for use in WebAssembly render mode.
/// </summary>
internal sealed class PersistingAuthenticationStateProvider : AuthenticationStateProvider, IHostEnvironmentAuthenticationStateProvider, IDisposable
{
    private readonly PersistentComponentState _state;
    private readonly PersistingComponentStateSubscription _subscription;
    private Task<AuthenticationState>? _authenticationStateTask;

    public PersistingAuthenticationStateProvider(PersistentComponentState state)
    {
        _state = state;
        _subscription = _state.RegisterOnPersisting(OnPersistingAsync, RenderMode.InteractiveWebAssembly);
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync() =>
        _authenticationStateTask ??
        throw new InvalidOperationException($"{nameof(GetAuthenticationStateAsync)} should only be called within a Razor component's DI scope.");

    public void SetAuthenticationState(Task<AuthenticationState> task)
    {
        _authenticationStateTask = task;
    }

    private async Task OnPersistingAsync()
    {
        var authenticationState = await GetAuthenticationStateAsync();
        var principal = authenticationState.User;

        if (principal.Identity?.IsAuthenticated == true)
        {
            // Example: persist identity claims (customize as needed)
            _state.PersistAsJson("AuthUser", new
            {
                Name = principal.Identity.Name,
                Claims = principal.Claims.Select(c => new { c.Type, c.Value }).ToList()
            });
        }
    }

    public void Dispose() => _subscription.Dispose();
}
