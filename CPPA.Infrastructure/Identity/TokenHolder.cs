using CPPA.Infrastructure.Caching;

namespace CPPA.Infrastructure.Identity;

public class TokenHolder(RedisCacheService redisCacheService)
{
    private readonly RedisCacheService _accessTokenCache = redisCacheService;

    public async Task SetAccessToken(string userId, string accessToken, TimeSpan expirationDuration)
    {
        await _accessTokenCache.SetAsync(userId + "_at", accessToken, expirationDuration);
    }

    public async Task<string?> GetAccessToken(string userId)
    {
        var accessToken = await _accessTokenCache.GetAsync<string>(userId + "_at");
        return accessToken;
    }
}
