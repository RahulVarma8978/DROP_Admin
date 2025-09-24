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
        /// Retrieves a subscription email by ID and decrypts the email address
        /// </summary>
        //public async Task<SubscriptionemailDTO> GetDecryptedSubscriptionEmailAsync(Guid id)
        //{
        //    try
        //    {
        //        var subscriptionEmail = await _consumerApiClient.GetSubscriptionEmailByIdAsync(id);
        //        if (subscriptionEmail != null && !string.IsNullOrEmpty(subscriptionEmail.EmailAddress))
        //        {
        //            // Decrypt the email address
        //            subscriptionEmail.EmailAddress = _emailEncryptionService.DecryptEmail(subscriptionEmail.EmailAddress);
        //        }
        //        return subscriptionEmail;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error retrieving and decrypting subscription email with ID: {Id}", id);
        //        throw;
        //    }
        //}

        /// <summary>
        /// Retrieves all subscription emails and decrypts their email addresses
        /// </summary>
        //public async Task<List<SubscriptionemailDTO>> GetAllDecryptedSubscriptionEmailsAsync()
        //{
        //    try
        //    {
        //        var subscriptionEmails = await _consumerApiClient.GetAllSubscriptionEmailsAsync();

        //        // Decrypt all email addresses
        //        foreach (var email in subscriptionEmails)
        //        {
        //            if (!string.IsNullOrEmpty(email.EmailAddress))
        //            {
        //                try
        //                {
        //                    email.EmailAddress = _emailEncryptionService.DecryptEmail(email.EmailAddress);
        //                }
        //                catch (Exception ex)
        //                {
        //                    _logger.LogWarning(ex, "Failed to decrypt email address for subscription ID: {Id}", email.Id);
        //                    // Keep the encrypted value if decryption fails
        //                }
        //            }
        //        }

        //        return subscriptionEmails;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error retrieving and decrypting subscription emails");
        //        throw;
        //    }
        //}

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