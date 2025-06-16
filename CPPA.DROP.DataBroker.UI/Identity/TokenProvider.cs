using Microsoft.Identity.Web;
using Microsoft.Kiota.Abstractions.Authentication;

namespace CPPA.DROP.DataBroker.UI.Identity
{
    public class TokenProvider : IAccessTokenProvider
    {
        private readonly ITokenAcquisition _tokenAcquisition;
        public string[] graphScopes { get; set; }
        public AllowedHostsValidator AllowedHostsValidator => new AllowedHostsValidator();

        public TokenProvider(ITokenAcquisition tokenAcquisition)
        {
            _tokenAcquisition = tokenAcquisition;
        }

        public async Task<string> GetAuthorizationTokenAsync(Uri uri, Dictionary<string, object> additionalAuthenticationContext = null,
            CancellationToken cancellationToken = default)
        {
            return await _tokenAcquisition.GetAccessTokenForUserAsync(graphScopes);
        }
    }
}
