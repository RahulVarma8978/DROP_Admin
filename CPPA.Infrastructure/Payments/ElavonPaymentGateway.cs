using CPPA.SharedKernel .Interfaces;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Text.Json;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.Infrastructure.Payments
{
    public class ElavonPaymentGateway : IPaymentGateway
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiEndpoint;
        private readonly string _apiKey;

        public ElavonPaymentGateway(IConfiguration configuration, HttpClient httpClient)
        {
            _httpClient = httpClient;
            _apiEndpoint = configuration["Elavon:ApiEndpoint"];
            _apiKey = configuration["Elavon:ApiKey"];
        }

        public async Task<string> CreatePaymentAsync(decimal amount, string currency, string description)
        {
            var requestBody = new
            {
                amount = amount,
                currency = currency,
                description = description
                // Map additional fields as needed based on Elavon's API
            };

            var request = new HttpRequestMessage(HttpMethod.Post, $"{_apiEndpoint}/payments")
            {
                Content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json")
            };

            request.Headers.Add("Authorization", $"Bearer {_apiKey}");

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var responseBody = await response.Content.ReadAsStringAsync();
            // Deserialize based on Elavon's API response structure
            var responseJson = JsonSerializer.Deserialize<JsonElement>(responseBody);
            var transactionId = responseJson.GetProperty("transactionId").GetString();

            return transactionId ?? string.Empty;
        }

        public async Task<bool> RefundPaymentAsync(string transactionId, decimal amount)
        {
            var requestBody = new
            {
                amount = amount
            };

            var request = new HttpRequestMessage(HttpMethod.Post, $"{_apiEndpoint}/payments/{transactionId}/refunds")
            {
                Content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json")
            };

            request.Headers.Add("Authorization", $"Bearer {_apiKey}");

            var response = await _httpClient.SendAsync(request);

            return response.IsSuccessStatusCode;
        }
    }
}
