using CPPA.Infrastructure.Identity;
using CPPA.SharedKernel.Requests;
using Microsoft.AspNetCore.Components.Authorization;

namespace CPPA.DROP.Consumer.UI.Services
{
    public class EmailVerificationApiService(IHttpClientFactory httpClientFactory, TokenHolder tokenHolder, AuthenticationStateProvider authenticationStateProvider,
        IConfiguration configuration, ILogger<EmailVerificationApiService> logger) : ApiService(httpClientFactory, tokenHolder, authenticationStateProvider, configuration, logger)
    {
        public virtual async Task InitiateVerificationAsync(string userId, string email)
        {
            var requestBody = new EmailVerificationRequest { UserId = userId, Email = email, Code = "" };
            //var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}email-verification/initiate", requestBody);
            var response = await SendRequestAsync(HttpMethod.Post, $"email-verification/initiate", requestBody);

            if (!response.IsSuccessStatusCode)
            {

                var errorMessage = GenerateErrorMessage(response);
                _logger.LogError(errorMessage);

                throw new ArgumentException(errorMessage);
            }
        }


        public virtual async Task<bool> VerifyCodeAsync(string userId, string email, string code)
        {
            var requestBody = new EmailVerificationRequest { UserId = userId, Email = email, Code = code };
            //var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}email-verification/verify", requestBody);
            var response = await SendRequestAsync(HttpMethod.Post, $"email-verification/verify", requestBody);

            if (response.IsSuccessStatusCode)
            {
                return true; // Verification successful
            }
            else
            {
                var errorMessage = GenerateErrorMessage(response);
                _logger.LogError(errorMessage);

                throw new InvalidOperationException(errorMessage);
            }
        }
        public virtual async Task ResendVerificationAsync(string userId, string email)
        {
            var requestBody = new EmailVerificationRequest { UserId = userId, Email = email, Code = "" };
            //var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}email-verification/resend", requestBody);
            var response = await SendRequestAsync(HttpMethod.Post, $"email-verification/resend", requestBody);

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = GenerateErrorMessage(response);
                _logger.LogError(errorMessage);

                throw new ArgumentException(errorMessage);
            }
        }
        public virtual async Task SendConfirmationEmailAsync(string userId, string email, string message)
        {
            var requestBody = new ConfirmationEmailRequest { UserId = userId, Email = email, Message = message };
            //var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}email-verification/send-confirmation", requestBody);
            var response = await SendRequestAsync(HttpMethod.Post, $"email-verification/send-confirmation", requestBody);

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = GenerateErrorMessage(response);
                _logger.LogError(errorMessage);

                throw new ArgumentException(errorMessage);
            }
        }
    }
}