using CPPA.SharedKernel.Interfaces;

namespace CPPA.Infrastructure.Identity;

public class TokenHolder(ICacheService redisCacheService)
{
    private readonly ICacheService _accessTokenCache = redisCacheService;

    public async Task SetAccessToken(string userId, string accessToken, TimeSpan expirationDuration)
    {
        await _accessTokenCache.SetAsync(userId + "_at", accessToken, expirationDuration);
    }

    public async Task<string?> GetAccessToken(string userId)
    {
        var accessToken = await _accessTokenCache.GetAsync<string>(userId + "_at");
        return accessToken;
    }

    public async Task<bool> AccessTokenExists(string userId)
    {
        var accessToken = await _accessTokenCache.GetAsync<string>(userId + "_at");
        return accessToken != null;
    }
}
