using CPPA.Infrastructure.Identity;
using CPPA.SharedKernel.Requests;
using Microsoft.AspNetCore.Components.Authorization;

namespace CPPA.DROP.Consumer.UI.Services
{
    public class PhoneVerificationApiService(IHttpClientFactory httpClientFactory, TokenHolder tokenHolder, AuthenticationStateProvider authenticationStateProvider, IConfiguration configuration, ILogger<PhoneVerificationApiService> logger) : ApiService(httpClientFactory, tokenHolder, authenticationStateProvider, configuration, logger)
    {
        public virtual async Task InitiateVerificationAsync(string userId, string phoneNumber)
        {
            var requestBody = new PhoneVerificationRequest { UserId = userId, PhoneNumber = phoneNumber, Code = "" };
            //var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}verification/initiate", requestBody);
            var response = await SendRequestAsync(HttpMethod.Post, $"verification/initiate", requestBody);

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = GenerateErrorMessage(response);
                _logger.LogError(errorMessage);

                throw new ArgumentException(errorMessage);
            }
        }
        public virtual async Task<bool> VerifyCodeAsync(string userId, string phoneNumber, string code)
        {
            var requestBody = new PhoneVerificationRequest { UserId = userId, PhoneNumber = phoneNumber, Code = code };
            //var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}verification/verify", requestBody);
            var response = await SendRequestAsync(HttpMethod.Post, $"verification/verify", requestBody);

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
        public virtual async Task ResendVerificationAsync(string userId, string phoneNumber)
        {
            var requestBody = new PhoneVerificationRequest { UserId = userId, PhoneNumber = phoneNumber, Code = "" };
            //var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}verification/resend", requestBody);
            var response = await SendRequestAsync(HttpMethod.Post, $"verification/resend", requestBody);

            if (!response.IsSuccessStatusCode)
            {

                var errorMessage = GenerateErrorMessage(response);
                _logger.LogError(errorMessage);

                throw new ArgumentException(errorMessage);
            }
        }

        // Landline Phone Verification

        public virtual async Task InitiateVoiceVerificationAsync(string userId, string phoneNumber)
        {
            var requestBody = new PhoneVerificationRequest { UserId = userId, PhoneNumber = phoneNumber, Code = "" };
            //var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}voice-verification/initiate", requestBody);
            var response = await SendRequestAsync(HttpMethod.Post, $"voice-verification/initiate", requestBody);

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = GenerateErrorMessage(response);
                _logger.LogError(errorMessage);

                throw new ArgumentException(errorMessage);
            }
        }
        public virtual async Task<bool> VerifyVoiceCodeAsync(string userId, string phoneNumber, string code)
        {
            var requestBody = new PhoneVerificationRequest { UserId = userId, PhoneNumber = phoneNumber, Code = code };
            //var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}voice-verification/verify", requestBody);
            var response = await SendRequestAsync(HttpMethod.Post, $"voice-verification/verify", requestBody);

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
        public virtual async Task ResendVoiceVerificationAsync(string userId, string phoneNumber)
        {
            var requestBody = new PhoneVerificationRequest { UserId = userId, PhoneNumber = phoneNumber, Code = "" };
            //var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}voice-verification/resend", requestBody);
            var response = await SendRequestAsync(HttpMethod.Post, $"voice-verification/resend", requestBody);

            if (!response.IsSuccessStatusCode)
            {

                var errorMessage = GenerateErrorMessage(response);
                _logger.LogError(errorMessage);

                throw new ArgumentException(errorMessage);
            }
        }


    }
}