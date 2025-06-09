using System.Collections.Concurrent;

namespace CPPA.Infrastructure.Identity;

public class TokenHolder
{
    private readonly ConcurrentDictionary<string, string> AccessTokens = new();

    public void SetAccessToken(string userId, string accessToken)
    {
        AccessTokens[userId] = accessToken;
    }

    public string? GetAccessToken(string userId)
    {
        AccessTokens.TryGetValue(userId, out var accessToken);
        return accessToken;
    }
}
