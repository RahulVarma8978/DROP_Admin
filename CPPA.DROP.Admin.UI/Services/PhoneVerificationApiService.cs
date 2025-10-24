using CPPA.SharedKernel.Requests;
using Microsoft.Identity.Abstractions;

namespace CPPA.DROP.Admin.UI.Services
{
    public class PhoneVerificationApiService : BaseApiCaller
    {
        private readonly ILogger<PhoneVerificationApiService> _logger;

        public PhoneVerificationApiService(
            IHttpClientFactory httpClientFactory,
            IDownstreamApi downstreamApi,
            IConfiguration configuration,
            ILogger<PhoneVerificationApiService> logger)
            : base(httpClientFactory, downstreamApi, configuration)
        {
            _logger = logger;
        }

        public virtual async Task InitiateVerificationAsync(string userId, string phoneNumber)
        {
            try
            {
                var requestBody = new PhoneVerificationRequest { UserId = userId, PhoneNumber = phoneNumber, Code = "" };
                var url = "api/verification/initiate";
                await sendRequestAsync<PhoneVerificationRequest, object>(HttpMethod.Post, url, requestBody);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error initiating phone verification");
                throw;
            }
        }

        public virtual async Task<bool> VerifyCodeAsync(string userId, string phoneNumber, string code)
        {
            try
            {
                var requestBody = new PhoneVerificationRequest { UserId = userId, PhoneNumber = phoneNumber, Code = code };
                var url = "api/verification/verify";
                await sendRequestAsync<PhoneVerificationRequest, object>(HttpMethod.Post, url, requestBody);
                return true; // Verification successful
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying phone code");
                throw;
            }
        }

        public virtual async Task ResendVerificationAsync(string userId, string phoneNumber)
        {
            try
            {
                var requestBody = new PhoneVerificationRequest { UserId = userId, PhoneNumber = phoneNumber, Code = "" };
                var url = "api/verification/resend";
                await sendRequestAsync<PhoneVerificationRequest, object>(HttpMethod.Post, url, requestBody);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resending phone verification");
                throw;
            }
        }

        public virtual async Task InitiateVoiceVerificationAsync(string userId, string phoneNumber)
        {
            try
            {
                var requestBody = new PhoneVerificationRequest { UserId = userId, PhoneNumber = phoneNumber, Code = "" };
                var url = "api/voice-verification/initiate";
                await sendRequestAsync<PhoneVerificationRequest, object>(HttpMethod.Post, url, requestBody);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error initiating voice verification");
                throw;
            }
        }

        public virtual async Task<bool> VerifyVoiceCodeAsync(string userId, string phoneNumber, string code)
        {
            try
            {
                var requestBody = new PhoneVerificationRequest { UserId = userId, PhoneNumber = phoneNumber, Code = code };
                var url = "api/voice-verification/verify";
                await sendRequestAsync<PhoneVerificationRequest, object>(HttpMethod.Post, url, requestBody);
                return true; // Verification successful
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying voice code");
                throw;
            }
        }

        public virtual async Task ResendVoiceVerificationAsync(string userId, string phoneNumber)
        {
            try
            {
                var requestBody = new PhoneVerificationRequest { UserId = userId, PhoneNumber = phoneNumber, Code = "" };
                var url = "api/voice-verification/resend";
                await sendRequestAsync<PhoneVerificationRequest, object>(HttpMethod.Post, url, requestBody);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resending voice verification");
                throw;
            }
        }
    }
}