using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using CPPA.Infrastructure.Identity;

namespace CPPA.DROP.Consumer.UI.Identity;

internal static class CookieOidcServiceCollectionExtensions
{
    public static IServiceCollection ConfigureCookieOidcRefresh(this IServiceCollection services, string cookieScheme, string oidcScheme)
    {
        services.AddSingleton<CookieOidcRefresher>();
        services.AddOptions<CookieAuthenticationOptions>(cookieScheme)
                .Configure<CookieOidcRefresher>((options, refresher) =>
                {
                    options.Events.OnValidatePrincipal = context =>
                        refresher.ValidateOrRefreshCookieAsync(context, oidcScheme);
                });

        services.AddOptions<OpenIdConnectOptions>(oidcScheme)
                .Configure(oidcOptions =>
                {
                    oidcOptions.Scope.Add(OpenIdConnectScope.OfflineAccess); // For refresh tokens
                    oidcOptions.SaveTokens = true; // Store tokens in cookie auth props
                });

        return services;
    }
}
