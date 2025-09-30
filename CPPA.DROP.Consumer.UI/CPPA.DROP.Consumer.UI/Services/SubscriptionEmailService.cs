using CPPA.SharedKernel.DTOs.Consumers;

namespace CPPA.DROP.Consumer.UI.Services
{
    public interface ISubscriptionEmailService
    {
       
        Task<SubscriptionemailDTO> CreateEncryptedSubscriptionEmailAsync(string plainTextEmail, bool isActive = true);
    }

    public class SubscriptionEmailService : ISubscriptionEmailService
    {
        private readonly ConsumerApiClient _consumerApiClient;
        private readonly IEmailEncryptionService _emailEncryptionService;
        private readonly ILogger<SubscriptionEmailService> _logger;

        public SubscriptionEmailService(
            ConsumerApiClient consumerApiClient,
            IEmailEncryptionService emailEncryptionService,
            ILogger<SubscriptionEmailService> logger)
        {
            _consumerApiClient = consumerApiClient;
            _emailEncryptionService = emailEncryptionService;
            _logger = logger;
        }

        

        /// <summary>
        /// Creates a new subscription email with encrypted email address
        /// </summary>
        public async Task<SubscriptionemailDTO> CreateEncryptedSubscriptionEmailAsync(string plainTextEmail, bool isActive = true)
        {
            try
            {
                // Encrypt the email before saving
                var encryptedEmail = _emailEncryptionService.EncryptEmail(plainTextEmail);

                var subscriptionEmailDto = new SubscriptionemailDTO
                {
                    EmailAddress = encryptedEmail,
                    Active = isActive
                };

                var subscriptionEmailId = await _consumerApiClient.CreateSubscriptionEmailAsync(subscriptionEmailDto);

                // Return a DTO with the created ID and original plain text email for display purposes
                return new SubscriptionemailDTO
                {

                    EmailAddress = plainTextEmail, // Return the original plain text for display
                    Active = isActive
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating encrypted subscription email");
                throw;
            }
        }
    }
}