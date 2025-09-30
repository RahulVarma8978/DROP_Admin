using CPPA.SharedKernel.Interfaces;

namespace CPPA.Infrastructure.Identity;

/// <summary>
/// Provides methods to store, retrieve, and check the existence of access tokens for users using a cache service.
/// </summary>
public class TokenHolder(ICacheService redisCacheService)
{
    private readonly ICacheService _accessTokenCache = redisCacheService;

    /// <summary>
    /// Stores the access token for a specific user with an expiration duration.
    /// </summary>
    /// <param name="userId">The unique identifier of the user.</param>
    /// <param name="accessToken">The access token to store.</param>
    /// <param name="expirationDuration">The duration after which the token expires.</param>
    public async Task SetAccessToken(string userId, string accessToken, TimeSpan expirationDuration)
    {
        await _accessTokenCache.SetAsync(userId + "_at", accessToken, expirationDuration);
    }

    /// <summary>
    /// Retrieves the access token for a specific user.
    /// </summary>
    /// <param name="userId">The unique identifier of the user.</param>
    /// <returns>The access token if it exists; otherwise, null.</returns>
    public async Task<string?> GetAccessToken(string userId)
    {
        var accessToken = await _accessTokenCache.GetAsync<string>(userId + "_at");
        return accessToken;
    }

    /// <summary>
    /// Checks if an access token exists for a specific user.
    /// </summary>
    /// <param name="userId">The unique identifier of the user.</param>
    /// <returns>True if the access token exists; otherwise, false.</returns>
    public async Task<bool> AccessTokenExists(string userId)
    {
        var accessToken = await _accessTokenCache.GetAsync<string>(userId + "_at");
        return accessToken != null;
    }
}
