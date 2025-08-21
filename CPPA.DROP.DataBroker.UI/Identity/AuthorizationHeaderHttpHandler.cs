using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Web;
using System.Net.Http.Headers;

namespace CPPA.DROP.DataBroker.UI.Identity
{
    public class AuthorizationHeaderHttpHandler : DelegatingHandler
    {
        private readonly ITokenAcquisition _tokenAcquisition;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthorizationHeaderHttpHandler> _logger;

        public AuthorizationHeaderHttpHandler(ITokenAcquisition tokenAcquisition, IConfiguration configuration, ILogger<AuthorizationHeaderHttpHandler> logger)
        {
            _tokenAcquisition = tokenAcquisition;
            _configuration = configuration;
            _logger = logger;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            // Get the scopes from configuration
            var scopes = _configuration["Api:Scopes"]?.Split(" ");
            if (scopes == null)
            {
                throw new InvalidOperationException("Api:Scopes configuration is missing.");
            }


            string accessToken;

            try
            {
                // Use ITokenAcquisition to get an access token for the logged-in user
                accessToken = await _tokenAcquisition.GetAccessTokenForUserAsync(scopes);
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Error acquiring access token for user.");

                // Handle exceptions related to token acquisition
                throw new InvalidOperationException("Failed to acquire access token.", ex);
            }


            // Attach the token to the Authorization header
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            // Continue the request pipeline
            return await base.SendAsync(request, cancellationToken);
        }
    }
}
