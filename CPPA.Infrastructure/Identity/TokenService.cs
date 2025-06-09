using CPPA.DROP.SharedKernel.Contracts.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Text.Json;

namespace CPPA.Infrastructure.Identity;

public class TokenService : ITokenService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<TokenService> _logger;
    private readonly string _identityServerUrl;
    private readonly string _clientId;
    private readonly string _clientSecret;

    public TokenService(
        IHttpContextAccessor httpContextAccessor,
        IHttpClientFactory httpClientFactory,
        ILogger<TokenService> logger,
        string identityServerUrl,
        string clientId,
        string clientSecret)
    {
        _httpContextAccessor = httpContextAccessor;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
        _identityServerUrl = identityServerUrl;
        _clientId = clientId;
        _clientSecret = clientSecret;
    }

    public async Task<string?> GetValidAccessTokenAsync()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null) return null;

        var accessToken = await httpContext.GetTokenAsync("access_token");
        if (!string.IsNullOrEmpty(accessToken) && !IsTokenExpired(accessToken))
            return accessToken;

        return await RefreshAccessTokenAsync();
    }

    private bool IsTokenExpired(string token)
    {
        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(token);
        return jwt.ValidTo < DateTime.UtcNow.AddMinutes(-2);
    }

    private async Task<string?> RefreshAccessTokenAsync()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null) return null;

        var refreshToken = await httpContext.GetTokenAsync("refresh_token");
        if (string.IsNullOrEmpty(refreshToken)) return null;

        var client = _httpClientFactory.CreateClient("TokenService");
        var request = new HttpRequestMessage(HttpMethod.Post, $"{_identityServerUrl}/connect/token")
        {
            Content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("grant_type", "refresh_token"),
                new KeyValuePair<string, string>("client_id", _clientId),
                new KeyValuePair<string, string>("refresh_token", refreshToken),
            })
        };
        request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");

        var response = await client.SendAsync(request);
        if (!response.IsSuccessStatusCode) return null;

        var content = await response.Content.ReadAsStringAsync();
        var tokenResponse = JsonSerializer.Deserialize<TokenResponse>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (tokenResponse == null || string.IsNullOrEmpty(tokenResponse.access_token)) return null;

        var authProperties = new AuthenticationProperties();
        authProperties.StoreTokens(new[]
        {
            new AuthenticationToken { Name = "access_token", Value = tokenResponse.access_token },
            new AuthenticationToken { Name = "refresh_token", Value = tokenResponse.refresh_token },
            new AuthenticationToken { Name = "expires_at", Value = DateTime.UtcNow.AddSeconds(tokenResponse.expires_in).ToString("o", CultureInfo.InvariantCulture) }
        });

        await httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, httpContext.User, authProperties);
        return tokenResponse.access_token;
    }
}
