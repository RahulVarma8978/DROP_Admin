using CPPA.SharedKernel.Requests;

namespace CPPA.DROP.Consumer.UI.Services
{
    public class EmailVerificationApiService : ApiService
    {

        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailVerificationApiService> _logger;
        private readonly string? _baseUrl;

        public EmailVerificationApiService(HttpClient httpClient, IConfiguration configuration, ILogger<EmailVerificationApiService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _baseUrl = _configuration["ApiSettings:BaseUrl"];
            _logger = logger;
        }


        public virtual async Task InitiateVerificationAsync(string userId, string email)
        {
            var requestBody = new EmailVerificationRequest { UserId = userId, Email = email, Code = "" };
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}email-verification/initiate", requestBody);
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
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}email-verification/verify", requestBody);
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
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}email-verification/resend", requestBody);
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
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}email-verification/send-confirmation", requestBody);
            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = GenerateErrorMessage(response);
                _logger.LogError(errorMessage);

                throw new ArgumentException(errorMessage);
            }
        }
    }
}