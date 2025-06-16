using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;

namespace CPPA.DROP.DataBroker.UI.Identity
{
    public class RevalidatingAuthStateProvider : RevalidatingServerAuthenticationStateProvider
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public RevalidatingAuthStateProvider(ILoggerFactory loggerFactory, IServiceScopeFactory scopeFactory)
            : base(loggerFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override TimeSpan RevalidationInterval => TimeSpan.FromMinutes(1); // Adjust as needed

        // Before using injected AuthenticationStateProvider, ensure this method returns true.
        // If false, redirect user to re-authenticate.
        protected override async Task<bool> ValidateAuthenticationStateAsync(
            AuthenticationState authenticationState, CancellationToken cancellationToken)
        {
            // Example: Use scope to resolve a service
            using var scope = _scopeFactory.CreateScope();
            var httpContextAccessor = scope.ServiceProvider.GetRequiredService<IHttpContextAccessor>();
            var user = authenticationState.User;
            if (!user.Identity?.IsAuthenticated ?? false)
            {
                return false; // User is not authenticated
            }

            // Optionally, validate the token with Entra ID (e.g., via Microsoft Graph)
            var token = user?.FindFirst("access_token")?.Value;
            if (string.IsNullOrEmpty(token))
            {
                return false; // Token is missing, force re-authentication
            }

            // In a real app, call Entra ID or check token expiration/revocation
            // For simplicity, assume valid unless explicitly revoked
            return true;
        }
    }
}
