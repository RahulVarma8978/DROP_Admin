namespace CPPA.DROP.SharedKernel.Contracts.Identity;

public class TokenResponse
{
    public string access_token { get; set; } = string.Empty;
    public string refresh_token { get; set; } = string.Empty;
    public int expires_in { get; set; }
}
