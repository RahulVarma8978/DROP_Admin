using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace CPPA.Infrastructure.Identity;

public sealed class CookieOidcRefresher(
    IOptionsMonitor<OpenIdConnectOptions> oidcOptionsMonitor,
    TokenHolder tokenHolder,
    ILogger<CookieOidcRefresher> logger)
{
    private readonly OpenIdConnectProtocolValidator _oidcTokenValidator = new() { RequireNonce = false };

    public async Task ValidateOrRefreshCookieAsync(CookieValidatePrincipalContext context, string oidcScheme)
    {
        logger.LogInformation("Validating or refreshing cookie");

        var sub = context.Principal?.FindFirstValue("sub");
        if (sub == null)
        {
            logger.LogWarning("Missing sub claim.");
            return;
        }

        var accessTokenExpirationText = context.Properties.GetTokenValue("expires_at");
        if (!DateTimeOffset.TryParse(accessTokenExpirationText, out var accessTokenExpiration))
        {
            logger.LogWarning("Could not parse expires_at token.");
            return;
        }

        var oidcOptions = oidcOptionsMonitor.Get(oidcScheme);
        var now = oidcOptions.TimeProvider!.GetUtcNow();
        if (now + TimeSpan.FromMinutes(0.5) < accessTokenExpiration)
        {
            // token hasn't expired, don't do anything. Set token if it isn't already cached.

            if (!await tokenHolder.AccessTokenExists(sub))
            {
                await tokenHolder.SetAccessToken(sub, context.Properties.GetTokenValue("access_token")!, accessTokenExpiration - now);
            }

            return;
        }

        var oidcConfig = await oidcOptions.ConfigurationManager!.GetConfigurationAsync(context.HttpContext.RequestAborted);
        var refreshToken = context.Properties.GetTokenValue("refresh_token");

        using var response = await oidcOptions.Backchannel.PostAsync(oidcConfig.TokenEndpoint,
            new FormUrlEncodedContent(new Dictionary<string, string?>
            {
                ["grant_type"] = "refresh_token",
                ["client_id"] = oidcOptions.ClientId,
                ["client_secret"] = oidcOptions.ClientSecret,
                ["scope"] = string.Join(" ", oidcOptions.Scope),
                ["refresh_token"] = refreshToken,
            }));

        if (!response.IsSuccessStatusCode)
        {
            context.RejectPrincipal();
            logger.LogWarning("Failed to refresh token.");
            return;
        }

        var refreshJson = await response.Content.ReadAsStringAsync();
        var message = new OpenIdConnectMessage(refreshJson);

        var validationParameters = oidcOptions.TokenValidationParameters.Clone();
        validationParameters.ValidIssuer = oidcConfig.Issuer;
        validationParameters.IssuerSigningKeys = oidcConfig.SigningKeys;

        var result = await oidcOptions.TokenHandler.ValidateTokenAsync(message.IdToken, validationParameters);
        if (!result.IsValid)
        {
            context.RejectPrincipal();
            logger.LogWarning("ID token validation failed.");
            return;
        }

        var validatedIdToken = JwtSecurityTokenConverter.Convert(result.SecurityToken as JsonWebToken);
        validatedIdToken.Payload["nonce"] = null;

        _oidcTokenValidator.ValidateTokenResponse(new()
        {
            ProtocolMessage = message,
            ClientId = oidcOptions.ClientId,
            ValidatedIdToken = validatedIdToken,
        });

        context.ShouldRenew = true;
        context.ReplacePrincipal(new ClaimsPrincipal(result.ClaimsIdentity));

        var expiresIn = int.Parse(message.ExpiresIn, NumberStyles.Integer, CultureInfo.InvariantCulture);
        var expiresAt = now + TimeSpan.FromSeconds(expiresIn);
        context.Properties.StoreTokens(new[]
        {
            new AuthenticationToken { Name = "access_token", Value = message.AccessToken },
            new AuthenticationToken { Name = "id_token", Value = message.IdToken },
            new AuthenticationToken { Name = "refresh_token", Value = message.RefreshToken },
            new AuthenticationToken { Name = "token_type", Value = message.TokenType },
            new AuthenticationToken { Name = "expires_at", Value = expiresAt.ToString("o", CultureInfo.InvariantCulture) }
        });


        await context.HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, context.Principal!, context.Properties);
        await tokenHolder.SetAccessToken(sub, message.AccessToken, TimeSpan.FromSeconds(expiresIn));
    }
}
