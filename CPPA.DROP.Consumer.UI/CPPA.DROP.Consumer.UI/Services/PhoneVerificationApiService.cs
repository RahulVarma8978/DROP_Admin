using CPPA.SharedKernel.Requests;

namespace CPPA.DROP.Consumer.UI.Services
{
    public class PhoneVerificationApiService : ApiService
    {

        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<PhoneVerificationApiService> _logger;
        private readonly string? _baseUrl;
        public PhoneVerificationApiService(HttpClient httpClient, IConfiguration configuration, ILogger<PhoneVerificationApiService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _baseUrl = _configuration["ApiSettings:BaseUrl"];
            _logger = logger;
        }


        public virtual async Task InitiateVerificationAsync(string userId, string phoneNumber)
        {
            var requestBody = new PhoneVerificationRequest { UserId = userId, PhoneNumber = phoneNumber, Code = "" };
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}verification/initiate", requestBody);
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
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}verification/verify", requestBody);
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
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}verification/resend", requestBody);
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
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}voice-verification/initiate", requestBody);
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
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}voice-verification/verify", requestBody);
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
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}voice-verification/resend", requestBody);
            if (!response.IsSuccessStatusCode)
            {

                var errorMessage = GenerateErrorMessage(response);
                _logger.LogError(errorMessage);

                throw new ArgumentException(errorMessage);
            }
        }


    }
}