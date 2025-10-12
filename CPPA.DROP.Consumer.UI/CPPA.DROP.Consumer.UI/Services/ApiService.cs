using CPPA.Infrastructure.Identity;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace CPPA.DROP.Consumer.UI.Services
{


    /// <summary>
    /// Abstract base class for API service classes in the Blazor WebAssembly application.
    /// Provides common functionality for sending HTTP requests with authentication, error message generation,
    /// and access token management. 
    /// 
    /// <para>
    /// <b>IMPORTANT:</b> All ApiService derived classes must only be injected within razor components/pages
    /// and must be registered as scoped services. This is to ensure that the AuthenticationStateProvider
    /// is correctly scoped to the user session, and used within the component/page lifecycle.
    /// </para>
    /// </summary>
    /// <remarks>
    /// This class is intended to be inherited by specific API service implementations.
    /// </remarks>
    public abstract class ApiService
    {
        protected readonly IHttpClientFactory _httpClientFactory;
        protected readonly TokenHolder _tokenHolder;
        protected readonly AuthenticationStateProvider _authenticationStateProvider;
        protected readonly IConfiguration _configuration;
        protected readonly ILogger _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiService"/> class.
        /// </summary>
        /// <param name="httpClientFactory">The HTTP client factory for creating named clients.</param>
        /// <param name="tokenHolder">The token holder service for managing access tokens.</param>
        /// <param name="authenticationStateProvider">The authentication state provider for retrieving user claims.</param>
        /// <param name="configuration">The application configuration.</param>
        /// <param name="logger">The logger instance for logging errors and information.</param>
        protected ApiService(
            IHttpClientFactory httpClientFactory,
            TokenHolder tokenHolder,
            AuthenticationStateProvider authenticationStateProvider,
            IConfiguration configuration,
            ILogger logger)
        {
            _httpClientFactory = httpClientFactory;
            _tokenHolder = tokenHolder;
            _authenticationStateProvider = authenticationStateProvider;
            _configuration = configuration;
            _logger = logger;
        }

        // TODO: add a way to differentiate between a development and production environment, and modify the error message
        // based on this
        /// <summary>
        /// Generates a detailed error message from an HTTP response.
        /// </summary>
        /// <param name="response">The HTTP response message.</param>
        /// <returns>A string containing the status code, reason phrase, and error content if available.</returns>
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

        /// <summary>
        /// Sends an HTTP request with the specified method, URL, and optional data.
        /// Automatically attaches the user's access token to the request headers.
        /// </summary>
        /// <typeparam name="TRequest">The type of the request payload.</typeparam>
        /// <param name="method">The HTTP method (GET, POST, etc.).</param>
        /// <param name="url">The request URL.</param>
        /// <param name="data">The request payload (optional).</param>
        /// <returns>The HTTP response message.</returns>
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

        /// <summary>0
        /// Retrieves the user's subject identifier ("sub" claim) from the authentication state.
        /// </summary>
        /// <returns>The subject identifier as a string, or an empty string if not found.</returns>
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