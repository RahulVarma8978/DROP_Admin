namespace CPPA.DROP.SharedKernel.Settings;

public class OidcConfig
{
    public string? Authority { get; set; }
    public string? ClientId { get; set; }
    public string? ClientSecret { get; set; }
    public string? Instance { get; set; } // OIDC scheme name
    public string Scope { get; set; } = "openid profile email offline_access";
    public string DropApi { get; set; } = string.Empty;
    public string? AuthnScheme { get; set; }

    public string? BaseUrl { get; set; }
}
