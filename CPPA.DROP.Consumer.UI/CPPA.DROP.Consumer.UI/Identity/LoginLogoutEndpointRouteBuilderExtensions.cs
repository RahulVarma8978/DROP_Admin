using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace CPPA.DROP.Consumer.UI.Identity;

internal static class LoginLogoutEndpointRouteBuilderExtensions
{
    public static IEndpointConventionBuilder MapLoginAndLogout(this IEndpointRouteBuilder endpoints, string oidcScheme)
    {
        var group = endpoints.MapGroup("");

        group.MapGet("/login", (string? returnUrl) =>
                TypedResults.Challenge(GetAuthProperties(returnUrl), [oidcScheme]))
            .AllowAnonymous();

        group.MapPost("/logout", ([FromForm] string? returnUrl) =>
                TypedResults.SignOut(GetAuthProperties(returnUrl),
                    [CookieAuthenticationDefaults.AuthenticationScheme, oidcScheme]));

        return group;
    }

    private static AuthenticationProperties GetAuthProperties(string? returnUrl)
    {
        const string pathBase = "/";

        if (string.IsNullOrEmpty(returnUrl))
        {
            returnUrl = pathBase;
        }
        else if (!Uri.IsWellFormedUriString(returnUrl, UriKind.Relative))
        {
            returnUrl = new Uri(returnUrl, UriKind.Absolute).PathAndQuery;
        }
        else if (returnUrl[0] != '/')
        {
            returnUrl = $"{pathBase}{returnUrl}";
        }

        return new AuthenticationProperties { RedirectUri = returnUrl };
    }
}
