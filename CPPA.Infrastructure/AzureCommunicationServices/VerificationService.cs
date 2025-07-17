using Azure;
using Azure.Communication.Email;
using Azure.Communication.Sms;
using Microsoft.Extensions.Configuration;
using System.Text.RegularExpressions;
using CPPA.SharedKernel.Interfaces;

namespace CPPA.Infrastructure.AzureCommunicationServices
{
    public class VerificationService : IVerificationService
    {
        private readonly SmsClient _smsClient;
        private readonly EmailClient _emailClient;
        private readonly IConfiguration _configuration;
        private readonly VerificationSessionService _sessionService;
        //  private readonly EventHubProducerClient _eventHubClient;

        public VerificationService(
            IConfiguration configuration,
            VerificationSessionService sessionService)
        {
            _configuration = configuration;
            _sessionService = sessionService;

            string connectionString = _configuration["AzureCommunicationServices:ConnectionString"];
            _smsClient = new SmsClient(connectionString);
            _emailClient = new EmailClient(connectionString);

            /**    string eventHubConnectionString = _configuration["EventHubs:ConnectionString"];
                string eventHubName = _configuration["EventHubs:EventHubName"];
                _eventHubClient = new EventHubProducerClient(eventHubConnectionString, eventHubName); **/
        }

        public async Task InitiateVerificationAsync(string userId, string contact, string channel)
        {
            if (channel == "sms" && !IsValidPhoneNumber(contact))
                throw new ArgumentException("Invalid phone number format");
            if (channel == "email" && !IsValidEmail(contact))
                throw new ArgumentException("Invalid email format");

            string code = GenerateVerificationCode();
            _sessionService.SetVerification(userId, new VerificationData
            {
                Code = code,
                Expiration = DateTime.UtcNow.AddMinutes(10),
                Contact = contact
            });

            if (channel == "sms")
            {
                var fromNumber = _configuration["AzureCommunicationServices:FromPhoneNumber"];
                await _smsClient.SendAsync(from: fromNumber, to: new[] { contact }, message: $"Your verification code is {code}");
            }
            else if (channel == "email")
            {
                var emailRecipients = new EmailRecipients(new[] { new Azure.Communication.Email.EmailAddress(contact) });
                var emailMessage = new EmailMessage(
                    senderAddress: _configuration["AzureCommunicationServices:SenderEmail"],
                    content: new EmailContent("DROP Verification") { PlainText = $"Your code is {code}." },
                    recipients: emailRecipients);
                await _emailClient.SendAsync(wait: WaitUntil.Completed, message: emailMessage);
            }

            string logMessage = $"VerificationInitiated|{userId}|Code sent to {contact} via {channel}|{DateTime.UtcNow}";
            // using EventDataBatch eventBatch = await _eventHubClient.CreateBatchAsync();
            // eventBatch.TryAdd(new EventData(Encoding.UTF8.GetBytes(logMessage)));
            //   await _eventHubClient.SendAsync(eventBatch);
        }

        public async Task<bool> VerifyCodeAsync(string userId, string contact, string code, string channel)
        {
            var verificationData = _sessionService.GetVerification(userId);
            if (verificationData == null)
                throw new InvalidOperationException("Verification not found");

            if (verificationData.Expiration < DateTime.UtcNow)
            {
                _sessionService.ClearVerification(userId);
                throw new InvalidOperationException("Verification code expired");
            }

            if (verificationData.Code != code || verificationData.Contact != contact)
                throw new InvalidOperationException("Invalid verification code or contact");

            // Log success without hashing
            string logMessage = $"VerificationCompleted|{userId}|{channel} verified|{DateTime.UtcNow}";
            //   using EventDataBatch eventBatch = await _eventHubClient.CreateBatchAsync();
            //   eventBatch.TryAdd(new EventData(Encoding.UTF8.GetBytes(logMessage)));
            //   await _eventHubClient.SendAsync(eventBatch);

            _sessionService.ClearVerification(userId);
            return true;
        }

        public async Task ResendVerificationAsync(string userId, string contact, string channel)
        {
            await InitiateVerificationAsync(userId, contact, channel);
        }
        public async Task SendConfirmationEmailAsync(string userId, string email, string message)
        {
            if (!IsValidEmail(email))
                throw new ArgumentException("Invalid email format");

            var emailRecipients = new EmailRecipients(new[] { new Azure.Communication.Email.EmailAddress(email) });
            var emailMessage = new EmailMessage(
                senderAddress: _configuration["AzureCommunicationServices:SenderEmail"],
                content: new EmailContent("DROP Request Confirmation") { PlainText = message },
                recipients: emailRecipients);

            await _emailClient.SendAsync(wait: WaitUntil.Completed, message: emailMessage);

            string logMessage = $"ConfirmationEmailSent|{userId}|Email sent to {email}|{DateTime.UtcNow}";

        }
        private bool IsValidPhoneNumber(string phoneNumber) => Regex.IsMatch(phoneNumber, @"^\+1\d{10}$");
        private bool IsValidEmail(string email) => Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        private string GenerateVerificationCode() => new Random().Next(100000, 999999).ToString();


    }
}