using CPPA.SharedKernel.Requests;
using Microsoft.Identity.Abstractions;

namespace CPPA.DROP.Admin.UI.Services
{
    public class EmailVerificationApiService : BaseApiCaller
    {
        private readonly ILogger<EmailVerificationApiService> _logger;

        public EmailVerificationApiService(
            IHttpClientFactory httpClientFactory,
            IDownstreamApi downstreamApi,
            IConfiguration configuration,
            ILogger<EmailVerificationApiService> logger)
            : base(httpClientFactory, downstreamApi, configuration)
        {
            _logger = logger;
        }

        public virtual async Task InitiateVerificationAsync(string userId, string email)
        {
            try
            {
                var requestBody = new EmailVerificationRequest { UserId = userId, Email = email, Code = "" };
                var url = "api/email-verification/initiate";
                await sendRequestAsync<EmailVerificationRequest, object>(HttpMethod.Post, url, requestBody);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error initiating email verification");
                throw;
            }
        }

        public virtual async Task<bool> VerifyCodeAsync(string userId, string email, string code)
        {
            try
            {
                var requestBody = new EmailVerificationRequest { UserId = userId, Email = email, Code = code };
                var url = "api/email-verification/verify";
                await sendRequestAsync<EmailVerificationRequest, object>(HttpMethod.Post, url, requestBody);
                return true; // Verification successful
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying email code");
                throw;
            }
        }

        public virtual async Task ResendVerificationAsync(string userId, string email)
        {
            try
            {
                var requestBody = new EmailVerificationRequest { UserId = userId, Email = email, Code = "" };
                var url = "api/email-verification/resend";
                await sendRequestAsync<EmailVerificationRequest, object>(HttpMethod.Post, url, requestBody);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resending email verification");
                throw;
            }
        }
    }
}