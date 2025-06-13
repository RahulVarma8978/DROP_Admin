using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Web;
using System.Net.Http.Headers;

namespace CPPA.DROP.DataBroker.UI.Identity
{
    public class AuthorizationHeaderHttpHandler : DelegatingHandler
    {
        private readonly ITokenAcquisition _tokenAcquisition;
        private readonly IConfiguration _configuration;

        public AuthorizationHeaderHttpHandler(ITokenAcquisition tokenAcquisition, IConfiguration configuration)
        {
            _tokenAcquisition = tokenAcquisition;
            _configuration = configuration;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            // Get the scopes from configuration
            var scopes = _configuration["Api:Scopes"]?.Split(" ");
            if (scopes == null)
            {
                throw new InvalidOperationException("Api:Scopes configuration is missing.");
            }

            // Use ITokenAcquisition to get an access token for the logged-in user
            var accessToken = await _tokenAcquisition.GetAccessTokenForUserAsync(scopes);

            // Attach the token to the Authorization header
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            // Continue the request pipeline
            return await base.SendAsync(request, cancellationToken);
        }
    }
}
