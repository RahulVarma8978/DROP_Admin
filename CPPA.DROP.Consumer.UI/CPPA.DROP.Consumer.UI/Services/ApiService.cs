using CPPA.Infrastructure.Identity;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace CPPA.DROP.Consumer.UI.Services
{


    // IMPORTANT: All ApiService derived classes must only be injected within razor components/pages
    // and must be registered as scoped services. This is to ensure that the AuthenticationStateProvider
    // is correctly scoped to the user session, and used within the component/page lifecycle.

    public abstract class ApiService
    {


        protected readonly IHttpClientFactory _httpClientFactory;
        protected readonly TokenHolder _tokenHolder;
        protected readonly AuthenticationStateProvider _authenticationStateProvider;
        protected readonly IConfiguration _configuration;
        protected readonly ILogger _logger;

        protected ApiService(IHttpClientFactory httpClientFactory, TokenHolder tokenHolder, AuthenticationStateProvider authenticationStateProvider, 
            IConfiguration configuration, ILogger logger)
        {
            _httpClientFactory = httpClientFactory;
            _tokenHolder = tokenHolder;
            _authenticationStateProvider = authenticationStateProvider;
            _configuration = configuration;
            _logger = logger;
        }


        // TODO: add a way to differentiate between a development and production environment, and modify the error message
        // based on this
        public string GenerateErrorMessage(HttpResponseMessage response)
        {

            var errorMessage = "";

            if (response != null)
            {
                errorMessage = $"Status Code: {response.StatusCode}\n" +
                    $"Reason: {response.ReasonPhrase}\n";


                if (response.Content != null)
                {
                    var errorContent = response.Content.ReadAsStringAsync().Result;
                    errorMessage += $"Message: {errorContent}\n";
                }
            }

            return errorMessage;
        }


        protected async Task<HttpResponseMessage> SendRequestAsync<TRequest>(
            HttpMethod method,
            string url,
            TRequest? data = default)
        {
            var client = _httpClientFactory.CreateClient("ConsumerApi");

            // Retrieve the access token from TokenHolder service here
            var sub = await GetSubFromClaims();
            var accessToken = await _tokenHolder.GetAccessToken(sub);

            if (!string.IsNullOrEmpty(accessToken))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            }
            else
            {
                _logger.LogError("Access token is null or empty.");
            }

            var requestMessage = new HttpRequestMessage(method, url)
            {
                Content = data != null
                    ? new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json")
                    : null
            };

            var response = await client.SendAsync(requestMessage);

            return response;
        }

        private async Task<string> GetSubFromClaims()
        {

            var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();

            if (authState == null)
            {
                _logger.LogError("Authentication state is null.");
                return "";
            }

            string? guidStr = authState.User.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;

            return guidStr!;
        }

    }
}