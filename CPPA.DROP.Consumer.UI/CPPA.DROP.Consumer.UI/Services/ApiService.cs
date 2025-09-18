using CPPA.Infrastructure.Identity;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace CPPA.DROP.Consumer.UI.Services
{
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
    }
}